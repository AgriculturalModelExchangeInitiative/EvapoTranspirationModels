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
#include "UseExtVaporPressure.h"
using namespace Monica_Evapotranspiration;
UseExtVaporPressure::UseExtVaporPressure() {}
void UseExtVaporPressure::Calculate_Model(EvapotranspirationState &s, EvapotranspirationState &s1, EvapotranspirationRate &r, EvapotranspirationAuxiliary &a, EvapotranspirationExogenous &ex)
{
    //- Name: UseExtVaporPressure -Version: 1, -Time step: 1
    //- Description:
    //            * Title: If Else unit 
    //            * Authors: Michael Berg-Mohnicke
    //            * Reference: None
    //            * Institution: ZALF e.V.
    //            * ExtendedDescription: None
    //            * ShortDescription: switches between two input values 
    //- inputs:
    //            * name: use_external_vapor_pressure
    //                          ** description : boolean condition to be met
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : BOOLEAN
    //                          ** default : false
    //                          ** unit : mm
    //            * name: external_vapor_pressure
    //                          ** description : value to be returned if condition is true
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 0
    //                          ** default : 0
    //                          ** unit : kPa
    //            * name: internal_vapor_pressure
    //                          ** description : value to be returned if condition is false
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 0
    //                          ** default : 0
    //                          ** unit : kPa
    //- outputs:
    //            * name: vapor_pressure
    //                          ** description : the output value
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** max : 
    //                          ** min : 0
    //                          ** unit : mm
    bool use_external_vapor_pressure = a.getuse_external_vapor_pressure();
    double external_vapor_pressure = a.getexternal_vapor_pressure();
    double internal_vapor_pressure = a.getinternal_vapor_pressure();
    double vapor_pressure;
    if (use_external_vapor_pressure)
    {
        vapor_pressure = external_vapor_pressure;
    }
    else
    {
        vapor_pressure = internal_vapor_pressure;
    }
    a.setvapor_pressure(vapor_pressure);
}