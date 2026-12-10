using System;
using System.Collections.Generic;
using System.Linq;    
using Models.Core;   
namespace Models.Crop2ML;

/// <summary>
///- Name: EquilibriumEvaporation -Version: 1.0, -Time step: 1
///- Description:
///            * Title: Equilibrium evaporation
///            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
///            * Reference: Priestley C.H.B. & Taylor R.J. (1972) Mon. Weather Rev. 100, 81-92; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 38 (val = delt / (delt + gamma) * rnet)
///            * Institution: INRAE
///            * ExtendedDescription: Equilibrium evaporation, in mm d-1, the radiative part of the Penman partition taken alone: eeq = delt / (delt + gamma) * Rn, the last line of the STICS function calceeq (utilities/climate/calceeq.f90 l. 38). It is the evaporation that a large, wet, uniform surface would sustain if the air passing over it were in equilibrium with it, so that the aerodynamic term vanishes; Priestley and Taylor observed that real evaporation from such a surface exceeds it by a roughly constant factor, which is the alpha applied downstream. The net radiation entering here is already a water depth, so no division by a latent heat occurs in this component. Because gamma is built from a fixed atmospheric pressure and delt from the mean daily temperature alone, this output depends on the weather only through temperature and global radiation: no humidity, no wind.
///            * ShortDescription: Equilibrium evaporation, the radiative part of the Penman partition, as the STICS function calceeq computes it.
///- inputs:
///            * name: slopeVapourPressure
///                          ** description : slope of the saturation vapour pressure curve; STICS delt
///                          ** inputtype : variable
///                          ** variablecategory : auxiliary
///                          ** datatype : DOUBLE
///                          ** min : 0
///                          ** max : 100
///                          ** default : 1.0975
///                          ** unit : mbar degC-1
///                          ** uri : https://github.com/SticsRPacks
///            * name: psychrometricConstant
///                          ** description : psychrometric constant; STICS gamma
///                          ** inputtype : variable
///                          ** variablecategory : auxiliary
///                          ** datatype : DOUBLE
///                          ** min : 0
///                          ** max : 1
///                          ** default : 0.65
///                          ** unit : mbar degC-1
///                          ** uri : https://github.com/SticsRPacks
///            * name: netRadiationEquivalentEvaporation
///                          ** description : net radiation as a water depth; STICS rnet
///                          ** inputtype : variable
///                          ** variablecategory : auxiliary
///                          ** datatype : DOUBLE
///                          ** min : -10
///                          ** max : 30
///                          ** default : 1.9238
///                          ** unit : mm d-1
///                          ** uri : https://github.com/SticsRPacks
///- outputs:
///            * name: equilibriumEvaporation
///                          ** description : equilibrium evaporation; STICS eeq
///                          ** datatype : DOUBLE
///                          ** variablecategory : auxiliary
///                          ** min : -10
///                          ** max : 30
///                          ** unit : mm d-1
///                          ** uri : https://github.com/SticsRPacks
/// </summary>
public class EquilibriumEvaporation
{

    
    /// <summary>
    /// Constructor of the EquilibriumEvaporation component")
    /// </summary>  
    public EquilibriumEvaporation() { }
    
    /// <summary>
    /// Algorithm of the EquilibriumEvaporation component
    /// </summary>
    public void  CalculateModel(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
    {
        double slopeVapourPressure = a.slopeVapourPressure;
        double psychrometricConstant = a.psychrometricConstant;
        double netRadiationEquivalentEvaporation = a.netRadiationEquivalentEvaporation;
        double equilibriumEvaporation;
        equilibriumEvaporation = equilibrium_from_intermediates(slopeVapourPressure, psychrometricConstant, netRadiationEquivalentEvaporation);
        a.equilibriumEvaporation= equilibriumEvaporation;
    }
    /// <summary>
    /// 
    /// </summary>
    public static double equilibrium_from_intermediates(double slope, double psychrometric_constant, double net_radiation)
    {
        double res_cyml;
        res_cyml = slope / (slope + psychrometric_constant) * net_radiation;
        return res_cyml;
    }
}