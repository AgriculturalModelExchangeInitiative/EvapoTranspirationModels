#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>

namespace Monica_Reference_Evapotranspiration_plus {
struct AMEIRefETPlusAuxiliary
{
    double stomata_resistance{100};
    double declination{0.0};
    double astronomic_daylength{0.0};
    double effective_daylength{0.0};
    double photoperiodic_daylength{0.0};
    double actual_global_radiation{0.0};
    double clear_day_radiation{0.0};
    double overcast_day_radiation{0.0};
    double phot_act_radiation_mean{0.0};
    double reference_evapotranspiration{0.0};
    double extraterrestrial_radiation{0.0};
    double saturated_vapor_pressure{0.0};
    double vapor_pressure{0.0};
    double net_radiation{0.0};
    double saturation_vapor_pressure_deficit{0.0};
};
}