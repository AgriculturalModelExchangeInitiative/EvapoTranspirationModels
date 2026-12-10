using System;
using System.Collections.Generic;
using System.Linq;    
using Models.Core;   
namespace Models.Crop2ML;

/// <summary>
///- Name: NetRadiationEquilibrium -Version: 1.0, -Time step: 1
///- Description:
///            * Title: Net radiation for the equilibrium evaporation
///            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
///            * Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 35 (rnet = (rg * (1 - alb) * 0.72 - 0.9504) / 2.5), with alb = 0.20 set at l. 29
///            * Institution: INRAE
///            * ExtendedDescription: Net radiation of the Priestley-Taylor path, in mm d-1 rather than MJ m-2 d-1: STICS divides by a hard-coded latent heat of 2.5 MJ kg-1 inside the expression itself, rnet = (Rg * (1 - albedo) * 0.72 - 0.9504) / 2.5, with the albedo set to 0.20 on the preceding line (utilities/climate/calceeq.f90 l. 29 and l. 35). The relationship is the regional one of Antonioletti and Brisson. Its net longwave term is the single constant 0.9504 MJ m-2 d-1: it does not depend on temperature, on humidity or on cloudiness, unlike the Brunt term that the STICS Penman path and most other AgMIP ET2 platforms use. That is the main structural difference to look at in the code comparison. The protocol NETRAD column is therefore not the same quantity: it is a Brunt-based net radiation in MJ m-2 d-1, so driving this path with it for the standardized-inputs step means dividing it by lambda and substituting one formulation for the other. That substitution is what the step is for, not an obstacle, but it is not a unit conversion of the same number. The shortwave transmission 0.72 and the longwave constant are exposed as inputs so the comparison can probe them, as is the albedo for the ALBEDO levels; the defaults reproduce STICS. The 2.5 MJ kg-1 is the latentHeat input itself, so the protocol lambda levels act here and nowhere else on this path: dividing the net radiation is the only route by which lambda reaches the Priestley-Taylor result.
///            * ShortDescription: Net radiation expressed directly as a water depth, after Antonioletti and Brisson, as STICS computes it in calceeq.f90. The net longwave loss is a constant here, which is the main structural difference from the Penman path.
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
///            * name: albedo
///                          ** description : surface albedo; hard-coded to 0.20 in STICS calceeq.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23
///                          ** inputtype : parameter
///                          ** parametercategory : constant
///                          ** datatype : DOUBLE
///                          ** min : 0
///                          ** max : 1
///                          ** default : 0.20
///                          ** unit : 
///                          ** uri : https://github.com/SticsRPacks
///            * name: latentHeat
///                          ** description : latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90, exposed here for the AgMIP ET2 lambda levels 2.45, 2.49 and 2.43
///                          ** inputtype : parameter
///                          ** parametercategory : constant
///                          ** datatype : DOUBLE
///                          ** min : 2
///                          ** max : 3
///                          ** default : 2.5
///                          ** unit : MJ kg-1
///                          ** uri : https://github.com/SticsRPacks
///            * name: transmissionCoefficient
///                          ** description : shortwave transmission coefficient of the Antonioletti & Brisson relationship; not a STICS parameter
///                          ** inputtype : parameter
///                          ** parametercategory : constant
///                          ** datatype : DOUBLE
///                          ** min : 0
///                          ** max : 1
///                          ** default : 0.72
///                          ** unit : 
///                          ** uri : https://github.com/SticsRPacks
///            * name: netLongwaveConstant
///                          ** description : constant net longwave loss of the Antonioletti & Brisson relationship; not a STICS parameter
///                          ** inputtype : parameter
///                          ** parametercategory : constant
///                          ** datatype : DOUBLE
///                          ** min : 0
///                          ** max : 10
///                          ** default : 0.9504
///                          ** unit : MJ m-2 d-1
///                          ** uri : https://github.com/SticsRPacks
///- outputs:
///            * name: netRadiationEquivalentEvaporation
///                          ** description : net radiation expressed as a water depth; STICS rnet in calceeq.f90
///                          ** datatype : DOUBLE
///                          ** variablecategory : auxiliary
///                          ** min : -10
///                          ** max : 30
///                          ** unit : mm d-1
///                          ** uri : https://github.com/SticsRPacks
/// </summary>
public class NetRadiationEquilibrium
{

    private double _albedo;
    /// <summary>
    /// Gets and sets the surface albedo; hard-coded to 0.20 in STICS calceeq.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23
    /// </summary>
    [Description("surface albedo; hard-coded to 0.20 in STICS calceeq.f90, exposed here for the AgMIP ET2 ALBEDO levels 0.12, 0.19 and 0.23")] 
    [Units("")] 
    //[Crop2ML(datatype="DOUBLE", min=0, max=1, default=0.20, parametercategory=constant, inputtype="parameter")] 
    public double albedo
    {
        get { return this._albedo; }
        set { this._albedo= value; } 
    }

    private double _latentHeat;
    /// <summary>
    /// Gets and sets the latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90, exposed here for the AgMIP ET2 lambda levels 2.45, 2.49 and 2.43
    /// </summary>
    [Description("latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90, exposed here for the AgMIP ET2 lambda levels 2.45, 2.49 and 2.43")] 
    [Units("MJ kg-1")] 
    //[Crop2ML(datatype="DOUBLE", min=2, max=3, default=2.5, parametercategory=constant, inputtype="parameter")] 
    public double latentHeat
    {
        get { return this._latentHeat; }
        set { this._latentHeat= value; } 
    }

    private double _transmissionCoefficient;
    /// <summary>
    /// Gets and sets the shortwave transmission coefficient of the Antonioletti & Brisson relationship; not a STICS parameter
    /// </summary>
    [Description("shortwave transmission coefficient of the Antonioletti & Brisson relationship; not a STICS parameter")] 
    [Units("")] 
    //[Crop2ML(datatype="DOUBLE", min=0, max=1, default=0.72, parametercategory=constant, inputtype="parameter")] 
    public double transmissionCoefficient
    {
        get { return this._transmissionCoefficient; }
        set { this._transmissionCoefficient= value; } 
    }

    private double _netLongwaveConstant;
    /// <summary>
    /// Gets and sets the constant net longwave loss of the Antonioletti & Brisson relationship; not a STICS parameter
    /// </summary>
    [Description("constant net longwave loss of the Antonioletti & Brisson relationship; not a STICS parameter")] 
    [Units("MJ m-2 d-1")] 
    //[Crop2ML(datatype="DOUBLE", min=0, max=10, default=0.9504, parametercategory=constant, inputtype="parameter")] 
    public double netLongwaveConstant
    {
        get { return this._netLongwaveConstant; }
        set { this._netLongwaveConstant= value; } 
    }

    
    /// <summary>
    /// Constructor of the NetRadiationEquilibrium component")
    /// </summary>  
    public NetRadiationEquilibrium() { }
    
    /// <summary>
    /// Algorithm of the NetRadiationEquilibrium component
    /// </summary>
    public void  CalculateModel(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
    {
        double globalRadiation = ex.globalRadiation;
        double netRadiationEquivalentEvaporation;
        netRadiationEquivalentEvaporation = (globalRadiation * (1.0 - albedo) * transmissionCoefficient - netLongwaveConstant) / latentHeat;
        a.netRadiationEquivalentEvaporation= netRadiationEquivalentEvaporation;
    }
}