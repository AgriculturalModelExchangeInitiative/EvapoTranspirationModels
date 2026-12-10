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
#include "SaturationVaporPressureDeficit.h"
using namespace Monica_Evapotranspiration;
SaturationVaporPressureDeficit::SaturationVaporPressureDeficit() {}
void SaturationVaporPressureDeficit::Calculate_Model(EvapotranspirationState &s, EvapotranspirationState &s1, EvapotranspirationRate &r, EvapotranspirationAuxiliary &a, EvapotranspirationExogenous &ex)
{
    //- Name: SaturationVaporPressureDeficit -Version: 1, -Time step: 1
    //- Description:
    //            * Title: MONICA saturation vapor pressure deficit
    //            * Authors: Claas Nendel (transcription into Crop2ML by Michael Berg-Mohnicke)
    //            * Reference: 
    //        
    //            * Institution: ZALF e.V.
    //            * ExtendedDescription: 
    //        
    //            * ShortDescription: Calculates saturation vapor pressure deficit as in the MONICA model
    //- inputs:
    //            * name: saturated_vapor_pressure
    //                          ** description : saturated vapor pressure
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 0
    //                          ** default : 0
    //                          ** unit : kPa
    //            * name: vapor_pressure
    //                          ** description : vapor pressure
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 0
    //                          ** default : 0
    //                          ** unit : kPa
    //- outputs:
    //            * name: saturation_vapor_pressure_deficit
    //                          ** description : saturation vapor pressure deficit
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 0
    //                          ** unit : kPa
    double saturated_vapor_pressure = a.getsaturated_vapor_pressure();
    double vapor_pressure = a.getvapor_pressure();
    double saturation_vapor_pressure_deficit;
    saturation_vapor_pressure_deficit = saturated_vapor_pressure - vapor_pressure;
    a.setsaturation_vapor_pressure_deficit(saturation_vapor_pressure_deficit);
}