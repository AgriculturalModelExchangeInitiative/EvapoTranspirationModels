using System;
using System.Collections.Generic;
using System.Linq;    
using Models.Core;   
namespace Models.Crop2ML;

/// <summary>
///- Name: NetRadiation -Version: 1.0, -Time step: 1
///- Description:
///            * Title: Net radiation
///            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
///            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 63 (Brunt net longwave Rglo) and l. 64 (rnetpen = (1 - 0.2) * trg - Rglo)
///            * Institution: INRAE
///            * ExtendedDescription: Net radiation available to the surface, in MJ m-2 d-1, as STICS computes it in the Penman path (utilities/climate/calpenman.f90 l. 63-64). The net longwave loss follows Brunt, Rglo = 4.9e-9 * (T + 273.16)**4 * (0.1 + 0.9 * fracinsol) * (0.56 - 0.08 * sqrt(e_a)), and is subtracted from the absorbed shortwave (1 - albedo) * Rg. It therefore depends on temperature, on air humidity and on cloudiness, which is the essential structural difference from the Priestley-Taylor path of the same model, where the longwave loss is a constant. STICS hard-codes the albedo at 0.2 in this subroutine; it is exposed here as an input so that the AgMIP ET2 sensitivity analysis can set the ALBEDO levels 0.12, 0.19 and 0.23, with 0.2 as the default that reproduces STICS. Both the net radiation and the net longwave loss are returned, the latter for diagnosis. Reported as NETRAD in the protocol, in the same unit.
///            * ShortDescription: Net radiation as the shortwave balance minus a Brunt-type net longwave loss, which STICS names Rglo. Reported as NETRAD in the AgMIP ET2 protocol, in the same unit.
///- inputs:
///            * name: globalRadiation
///                          ** description : global incident shortwave radiation; STICS trg, protocol SRAD
///                          ** inputtype : variable
///                          ** variablecategory : exogenous
///                          ** datatype : DOUBLE
///                          ** min : 0
///                          ** max : 50
///                          ** default : 10.0
///                          ** unit : MJ m-2 d-1
///                          ** uri : https://github.com/SticsRPacks
///            * name: meanTemperature
///                          ** description : mean air temperature of the day; STICS tmoy, protocol TAVD
///                          ** inputtype : variable
///                          ** variablecategory : exogenous
///                          ** datatype : DOUBLE
///                          ** min : -50
///                          ** max : 60
///                          ** default : 15.0
///                          ** unit : degC
///                          ** uri : https://github.com/SticsRPacks
///            * name: vapourPressure
///                          ** description : vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)
///                          ** inputtype : variable
///                          ** variablecategory : exogenous
///                          ** datatype : DOUBLE
///                          ** min : 0
///                          ** max : 100
///                          ** default : 10.0
///                          ** unit : mbar
///                          ** uri : https://github.com/SticsRPacks
///            * name: insolationFraction
///                          ** description : relative insolation fraction; STICS fracinsol
///                          ** inputtype : variable
///                          ** variablecategory : auxiliary
///                          ** datatype : DOUBLE
///                          ** min : 0
///                          ** max : 1
///                          ** default : 0.5082
///                          ** unit : 
///                          ** uri : https://github.com/SticsRPacks
///            * name: albedo
///                          ** description : surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23
///                          ** inputtype : parameter
///                          ** parametercategory : constant
///                          ** datatype : DOUBLE
///                          ** min : 0
///                          ** max : 1
///                          ** default : 0.2
///                          ** unit : 
///                          ** uri : https://github.com/SticsRPacks
///- outputs:
///            * name: netLongwaveRadiation
///                          ** description : net outgoing longwave radiation; STICS Rglo
///                          ** datatype : DOUBLE
///                          ** variablecategory : auxiliary
///                          ** min : 0
///                          ** max : 30
///                          ** unit : MJ m-2 d-1
///                          ** uri : https://github.com/SticsRPacks
///            * name: netRadiation
///                          ** description : net radiation; STICS rnetpen, protocol NETRAD
///                          ** datatype : DOUBLE
///                          ** variablecategory : auxiliary
///                          ** min : -20
///                          ** max : 40
///                          ** unit : MJ m-2 d-1
///                          ** uri : https://github.com/SticsRPacks
/// </summary>
public class NetRadiation
{

    private double _albedo;
    /// <summary>
    /// Gets and sets the surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23
    /// </summary>
    [Description("surface albedo; hard-coded to 0.2 in STICS calpenman.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23")] 
    [Units("")] 
    //[Crop2ML(datatype="DOUBLE", min=0, max=1, default=0.2, parametercategory=constant, inputtype="parameter")] 
    public double albedo
    {
        get { return this._albedo; }
        set { this._albedo= value; } 
    }

    
    /// <summary>
    /// Constructor of the NetRadiation component")
    /// </summary>  
    public NetRadiation() { }
    
    /// <summary>
    /// Algorithm of the NetRadiation component
    /// </summary>
    public void  CalculateModel(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
    {
        double globalRadiation = ex.globalRadiation;
        double meanTemperature = ex.meanTemperature;
        double vapourPressure = ex.vapourPressure;
        double insolationFraction = a.insolationFraction;
        double netLongwaveRadiation;
        double netRadiation;
        double STEFAN_BOLTZMANN_DAILY = 4.9e-9;
        double ZERO_CELSIUS_IN_KELVIN = 273.16;
        double CLOUDINESS_OFFSET = 0.1;
        double CLOUDINESS_SLOPE = 0.9;
        double BRUNT_A = 0.56;
        double BRUNT_B = 0.08;
        netLongwaveRadiation = STEFAN_BOLTZMANN_DAILY * (Math.Pow((meanTemperature + ZERO_CELSIUS_IN_KELVIN), 4) * (CLOUDINESS_OFFSET + (CLOUDINESS_SLOPE * insolationFraction)) * (BRUNT_A - (BRUNT_B * Math.Sqrt(vapourPressure))));
        netRadiation = (1.0 - albedo) * globalRadiation - netLongwaveRadiation;
        a.netLongwaveRadiation= netLongwaveRadiation;
        a.netRadiation= netRadiation;
    }
}