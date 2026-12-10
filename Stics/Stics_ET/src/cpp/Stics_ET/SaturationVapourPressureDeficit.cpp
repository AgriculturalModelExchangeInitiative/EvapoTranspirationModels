#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
#include <numeric>
#include <algorithm>
#include <array>
#include <map>
#include <set>
#include <tuple>
#include "SaturationVapourPressureDeficit.h"
namespace Stics_ET {

SaturationVapourPressureDeficit::SaturationVapourPressureDeficit() {}
void SaturationVapourPressureDeficit::Calculate_Model(SticsPriestleyTaylorStdState &s, SticsPriestleyTaylorStdState &s1, SticsPriestleyTaylorStdRate &r, SticsPriestleyTaylorStdAuxiliary &a, SticsPriestleyTaylorStdExogenous &ex)
{
    //- Name: SaturationVapourPressureDeficit -Version: 1.0, -Time step: 1
    //- Description:
    //            * Title: Saturation vapour pressure deficit
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: Alt, Jean (1978) Formules empiriques pour la Pression de saturation de la Vapeur d'eau, INRA; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 56 (dsat = get_dsat(tmoy, tpm)); get_dsat at utilities/climate/climate_utils.f90 l. 111-115; tvar at l. 71-76
    //            * Institution: INRAE
    //            * ExtendedDescription: Saturation vapour pressure deficit of the air, in mbar, from the STICS function get_dsat (utilities/climate/climate_utils.f90 l. 111-115): dsat = max(0, e_sat(T) - e_a), where e_sat is the same Alt (1978) tvar used for the slope and e_a is the measured vapour pressure. Two consequences matter for the AgMIP ET2 comparison. First, the deficit is computed at the mean daily temperature, not as the FAO-56 average of the deficits at Tmax and Tmin, which biases it low whenever the diurnal range is wide. Second, the floor at zero is active on saturated days and makes the aerodynamic term of the Penman formula vanish rather than go negative. The saturation vapour pressure is also returned, so a caller can recover the deficit convention it needs. Reported as VPD in the protocol, which asks for kPa: divide by 10.
    //            * ShortDescription: Vapour pressure deficit of the air, floored at zero, as the STICS function get_dsat computes it. Reported as VPD in the AgMIP ET2 protocol, there in kPa (divide this output by 10).
    //- inputs:
    //            * name: meanTemperature
    //                          ** description : mean air temperature of the day; STICS tmoy, protocol TAVD
    //                          ** inputtype : variable
    //                          ** variablecategory : exogenous
    //                          ** datatype : DOUBLE
    //                          ** min : -50
    //                          ** max : 60
    //                          ** default : 15.0
    //                          ** unit : degC
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: vapourPressure
    //                          ** description : vapour pressure in air; STICS tpm, protocol VPRSD (there in kPa, multiply by 10)
    //                          ** inputtype : variable
    //                          ** variablecategory : exogenous
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 100
    //                          ** default : 10.0
    //                          ** unit : mbar
    //                          ** uri : https://github.com/SticsRPacks
    //- outputs:
    //            * name: saturationDeficit
    //                          ** description : saturation vapour pressure deficit; STICS dsat
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : 0
    //                          ** max : 100
    //                          ** unit : mbar
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: saturationVapourPressure
    //                          ** description : saturation vapour pressure at the mean air temperature; protocol VPRSAT (there in kPa)
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : 0
    //                          ** max : 200
    //                          ** unit : mbar
    //                          ** uri : https://github.com/SticsRPacks
    double meanTemperature = ex.getmeanTemperature();
    double vapourPressure = ex.getvapourPressure();
    double saturationDeficit;
    double saturationVapourPressure;
    saturationVapourPressure = tvar(meanTemperature);
    saturationDeficit = std::max(saturationVapourPressure - vapourPressure, 0.0);
    a.setsaturationDeficit(saturationDeficit);
    a.setsaturationVapourPressure(saturationVapourPressure);
}
double SaturationVapourPressureDeficit::tvar(double temperature)
{
    double res_cyml;
    double PI = 3.14159265;
    double DEGREES_PER_HALF_TURN = 180.0;
    double TVAR_SCALE = 6.1070;
    double TVAR_EXPONENT = 8.827;
    double TVAR_TEMPERATURE_DIVISOR = 3.0;
    res_cyml = TVAR_SCALE * std::pow((1.0 + (std::sqrt(2.0) * std::sin(temperature / TVAR_TEMPERATURE_DIVISOR * (PI / DEGREES_PER_HALF_TURN)))), TVAR_EXPONENT);
    return res_cyml;
}
}
