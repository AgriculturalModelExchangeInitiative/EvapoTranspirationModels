#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Monica_Reference_Evapotranspiration_plus {
class AMEIRefETplusAuxiliary
{
    private:
        double stomata_resistance ;
        double declination ;
        double astronomic_daylength ;
        double effective_daylength ;
        double photoperiodic_daylength ;
        double actual_global_radiation ;
        double clear_day_radiation ;
        double overcast_day_radiation ;
        double phot_act_radiation_mean ;
        double reference_evapotranspiration ;
        double extraterrestrial_radiation ;
        double saturated_vapor_pressure ;
        double vapor_pressure ;
        double net_radiation ;
        double saturation_vapor_pressure_deficit ;
    public:
        AMEIRefETplusAuxiliary();
        double getstomata_resistance();
        void setstomata_resistance(double _stomata_resistance);
        double getdeclination();
        void setdeclination(double _declination);
        double getastronomic_daylength();
        void setastronomic_daylength(double _astronomic_daylength);
        double geteffective_daylength();
        void seteffective_daylength(double _effective_daylength);
        double getphotoperiodic_daylength();
        void setphotoperiodic_daylength(double _photoperiodic_daylength);
        double getactual_global_radiation();
        void setactual_global_radiation(double _actual_global_radiation);
        double getclear_day_radiation();
        void setclear_day_radiation(double _clear_day_radiation);
        double getovercast_day_radiation();
        void setovercast_day_radiation(double _overcast_day_radiation);
        double getphot_act_radiation_mean();
        void setphot_act_radiation_mean(double _phot_act_radiation_mean);
        double getreference_evapotranspiration();
        void setreference_evapotranspiration(double _reference_evapotranspiration);
        double getextraterrestrial_radiation();
        void setextraterrestrial_radiation(double _extraterrestrial_radiation);
        double getsaturated_vapor_pressure();
        void setsaturated_vapor_pressure(double _saturated_vapor_pressure);
        double getvapor_pressure();
        void setvapor_pressure(double _vapor_pressure);
        double getnet_radiation();
        void setnet_radiation(double _net_radiation);
        double getsaturation_vapor_pressure_deficit();
        void setsaturation_vapor_pressure_deficit(double _saturation_vapor_pressure_deficit);

};
}
