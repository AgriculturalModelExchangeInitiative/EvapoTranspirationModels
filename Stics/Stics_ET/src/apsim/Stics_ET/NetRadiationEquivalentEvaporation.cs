using System;
using System.Collections.Generic;
using System.Linq;    
using Models.Core;   
namespace Models.Crop2ML;

/// <summary>
///- Name: NetRadiationEquivalentEvaporation -Version: 1.0, -Time step: 1
///- Description:
///            * Title: Net radiation as equivalent evaporation
///            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
///            * Reference: Allen R.G. et al. (1998) FAO Irrigation and Drainage Paper 56, eqn 20; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), path relative to stics/src/: utilities/climate/calceeq.f90 l. 35, where the division by 2.5 is embedded in the net radiation expression
///            * Institution: INRAE
///            * ExtendedDescription: One division, net radiation over the latent heat of vaporisation, turning an energy flux in MJ m-2 d-1 into the depth of water that flux would evaporate, in mm d-1. FAO-56 calls the result the equivalent evaporation and writes the division as the factor 0.408, which is 1 / 2.45; STICS embeds it in calceeq (utilities/climate/calceeq.f90 l. 35) with the constant 2.5, so 0.400, a 2 percent difference. This unit exists so that a composition can be driven by the AgMIP Wheat ET study 2 NETRAD column, which is given in MJ m-2 d-1, while the STICS Priestley-Taylor chain downstream consumes a water depth. Without it the division falls to the caller, where forgetting it does not fail but returns a potential evapotranspiration about 2.5 times too large. It is also the only place where the protocol LAMBDA level acts on that chain, the 2.5 MJ kg-1 of calceeq being replaced by the supplied value. Note that this is a unit conversion of one and the same quantity, not a change of formulation: it does not make a Brunt-based net radiation comparable with the Antonioletti and Brisson one that NetRadiationEquilibrium computes, which is a different number for a different reason.
///            * ShortDescription: Divides a net radiation by the latent heat of vaporisation, giving the equivalent evaporation in mm d-1.
///- inputs:
///            * name: netRadiation
///                          ** description : net radiation; AgMIP ET2 protocol NETRAD, or any net radiation expressed as an energy flux
///                          ** inputtype : variable
///                          ** variablecategory : exogenous
///                          ** datatype : DOUBLE
///                          ** min : -20
///                          ** max : 40
///                          ** default : 4.8096
///                          ** unit : MJ m-2 d-1
///                          ** uri : https://github.com/SticsRPacks
///            * name: latentHeat
///                          ** description : latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90 l. 35, exposed here for the AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43
///                          ** inputtype : parameter
///                          ** parametercategory : constant
///                          ** datatype : DOUBLE
///                          ** min : 2
///                          ** max : 3
///                          ** default : 2.5
///                          ** unit : MJ kg-1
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
public class NetRadiationEquivalentEvaporation
{

    private double _latentHeat;
    /// <summary>
    /// Gets and sets the latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90 l. 35, exposed here for the AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43
    /// </summary>
    [Description("latent heat of vaporisation; hard-coded to 2.5 in STICS calceeq.f90 l. 35, exposed here for the AgMIP ET2 LAMBDA levels 2.45, 2.49 and 2.43")] 
    [Units("MJ kg-1")] 
    //[Crop2ML(datatype="DOUBLE", min=2, max=3, default=2.5, parametercategory=constant, inputtype="parameter")] 
    public double latentHeat
    {
        get { return this._latentHeat; }
        set { this._latentHeat= value; } 
    }

    
    /// <summary>
    /// Constructor of the NetRadiationEquivalentEvaporation component")
    /// </summary>  
    public NetRadiationEquivalentEvaporation() { }
    
    /// <summary>
    /// Algorithm of the NetRadiationEquivalentEvaporation component
    /// </summary>
    public void  CalculateModel(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
    {
        double netRadiation = ex.netRadiation;
        double netRadiationEquivalentEvaporation;
        netRadiationEquivalentEvaporation = netRadiation / latentHeat;
        a.netRadiationEquivalentEvaporation= netRadiationEquivalentEvaporation;
    }
}