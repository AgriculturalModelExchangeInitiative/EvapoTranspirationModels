using System;
using System.Collections.Generic;
using System.Linq;    
using Models.Core;   
namespace Models.Crop2ML;

/// <summary>
///- Name: SlopeSaturationVapourPressure -Version: 1.0, -Time step: 1
///- Description:
///            * Title: Slope of the saturation vapour pressure curve
///            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
///            * Reference: Alt, Jean (1978) Formules empiriques pour la Pression de saturation de la Vapeur d'eau, INRA; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 32 and utilities/climate/calpenman.f90 l. 54 (delt = tvar(t+0.5) - tvar(t-0.5)); tvar at utilities/climate/climate_utils.f90 l. 71-76; degrees_to_rad at utilities/math_utils.f90 l. 8-11
///            * Institution: INRAE
///            * ExtendedDescription: Slope of the saturation vapour pressure curve, in mbar degC-1. STICS does not differentiate its saturation vapour pressure function analytically: it takes the centred finite difference delt = tvar(T + 0.5) - tvar(T - 0.5) over one degree, identically in utilities/climate/calceeq.f90 l. 32 and utilities/climate/calpenman.f90 l. 54. The underlying tvar (utilities/climate/climate_utils.f90 l. 71-76) is the Alt (1978) INRA empirical form e_sat(T) = 6.1070 * (1 + sqrt(2) * sin(rad(T / 3)))**8.827, not Magnus or Tetens, so both the slope and its temperature dependence differ slightly from the FAO-56 expression that most other AgMIP ET2 platforms use. The one-degree difference quotient is itself a small approximation of the derivative, second order in the step, and is reproduced here as coded rather than improved. Reported as SLOPE in the protocol, which asks for kPa degC-1: divide by 10.
///            * ShortDescription: Slope of the saturation vapour pressure curve, obtained as a centred finite difference over one degree rather than as the analytical derivative. Reported as SLOPE in the AgMIP ET2 protocol, there in kPa degC-1 (divide this output by 10).
///- inputs:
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
///- outputs:
///            * name: slopeVapourPressure
///                          ** description : slope of the saturation vapour pressure curve; STICS delt or deltat
///                          ** datatype : DOUBLE
///                          ** variablecategory : auxiliary
///                          ** min : 0
///                          ** max : 100
///                          ** unit : mbar degC-1
///                          ** uri : https://github.com/SticsRPacks
/// </summary>
public class SlopeSaturationVapourPressure
{

    
    /// <summary>
    /// Constructor of the SlopeSaturationVapourPressure component")
    /// </summary>  
    public SlopeSaturationVapourPressure() { }
    
    /// <summary>
    /// Algorithm of the SlopeSaturationVapourPressure component
    /// </summary>
    public void  CalculateModel(SticsPriestleyTaylorStdState s, SticsPriestleyTaylorStdState s1, SticsPriestleyTaylorStdRate r, SticsPriestleyTaylorStdAuxiliary a, SticsPriestleyTaylorStdExogenous ex)
    {
        double meanTemperature = ex.meanTemperature;
        double slopeVapourPressure;
        double SLOPE_HALF_INTERVAL = 0.5;
        slopeVapourPressure = tvar(meanTemperature + SLOPE_HALF_INTERVAL) - tvar(meanTemperature - SLOPE_HALF_INTERVAL);
        a.slopeVapourPressure= slopeVapourPressure;
    }
    /// <summary>
    /// 
    /// </summary>
    public static double tvar(double temperature)
    {
        double res_cyml;
        double PI = 3.14159265;
        double DEGREES_PER_HALF_TURN = 180.0;
        double TVAR_SCALE = 6.1070;
        double TVAR_EXPONENT = 8.827;
        double TVAR_TEMPERATURE_DIVISOR = 3.0;
        res_cyml = TVAR_SCALE * Math.Pow((1.0 + (Math.Sqrt(2.0) * Math.Sin(temperature / TVAR_TEMPERATURE_DIVISOR * (PI / DEGREES_PER_HALF_TURN)))), TVAR_EXPONENT);
        return res_cyml;
    }
}