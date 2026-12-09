#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Monica_Evapotranspiration {
class EvapotranspirationAuxiliary
{
    private:
        bool use_external_vapor_pressure ;
        double external_vapor_pressure ;
        bool calc_stomata_resistance ;
        double fixed_stomata_resistance ;
        double gross_photosynthesis_reference_mol ;
        bool use_external_et0 ;
        double external_et0 ;
        double declination ;
        double astronomic_daylength ;
        double effective_daylength ;
        double photoperiodic_daylength ;
        double actual_global_radiation ;
        double extraterrestrial_radiation ;
        double clear_day_radiation ;
        double overcast_day_radiation ;
        double phot_act_radiation_mean ;
        double reference_evapotranspiration ;
        double potential_evapotranspiration ;
        double evaporated_from_surface ;
        double actual_evaporation ;
        double actual_transpiration ;
        double actual_evapotranspiration ;
        std::vector<double> evaporation ;
        std::vector<double> transpiration ;
        std::vector<double> evapotranspiration ;
        double vapor_pressure ;
        double internal_vapor_pressure ;
        double internal_et0 ;
        double saturated_vapor_pressure ;
        double saturation_vapor_pressure_deficit ;
        double stomata_resistance ;
        double calculated_stomata_resistance ;
        double net_radiation ;
        double et0 ;
    public:
        EvapotranspirationAuxiliary();
        bool getuse_external_vapor_pressure();
        void setuse_external_vapor_pressure(bool _use_external_vapor_pressure);
        double getexternal_vapor_pressure();
        void setexternal_vapor_pressure(double _external_vapor_pressure);
        bool getcalc_stomata_resistance();
        void setcalc_stomata_resistance(bool _calc_stomata_resistance);
        double getfixed_stomata_resistance();
        void setfixed_stomata_resistance(double _fixed_stomata_resistance);
        double getgross_photosynthesis_reference_mol();
        void setgross_photosynthesis_reference_mol(double _gross_photosynthesis_reference_mol);
        bool getuse_external_et0();
        void setuse_external_et0(bool _use_external_et0);
        double getexternal_et0();
        void setexternal_et0(double _external_et0);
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
        double getextraterrestrial_radiation();
        void setextraterrestrial_radiation(double _extraterrestrial_radiation);
        double getclear_day_radiation();
        void setclear_day_radiation(double _clear_day_radiation);
        double getovercast_day_radiation();
        void setovercast_day_radiation(double _overcast_day_radiation);
        double getphot_act_radiation_mean();
        void setphot_act_radiation_mean(double _phot_act_radiation_mean);
        double getreference_evapotranspiration();
        void setreference_evapotranspiration(double _reference_evapotranspiration);
        double getpotential_evapotranspiration();
        void setpotential_evapotranspiration(double _potential_evapotranspiration);
        double getevaporated_from_surface();
        void setevaporated_from_surface(double _evaporated_from_surface);
        double getactual_evaporation();
        void setactual_evaporation(double _actual_evaporation);
        double getactual_transpiration();
        void setactual_transpiration(double _actual_transpiration);
        double getactual_evapotranspiration();
        void setactual_evapotranspiration(double _actual_evapotranspiration);
        std::vector<double> & getevaporation();
        void setevaporation(const std::vector<double> &  _evaporation);
        std::vector<double> & gettranspiration();
        void settranspiration(const std::vector<double> &  _transpiration);
        std::vector<double> & getevapotranspiration();
        void setevapotranspiration(const std::vector<double> &  _evapotranspiration);
        double getvapor_pressure();
        void setvapor_pressure(double _vapor_pressure);
        double getinternal_vapor_pressure();
        void setinternal_vapor_pressure(double _internal_vapor_pressure);
        double getinternal_et0();
        void setinternal_et0(double _internal_et0);
        double getsaturated_vapor_pressure();
        void setsaturated_vapor_pressure(double _saturated_vapor_pressure);
        double getsaturation_vapor_pressure_deficit();
        void setsaturation_vapor_pressure_deficit(double _saturation_vapor_pressure_deficit);
        double getstomata_resistance();
        void setstomata_resistance(double _stomata_resistance);
        double getcalculated_stomata_resistance();
        void setcalculated_stomata_resistance(double _calculated_stomata_resistance);
        double getnet_radiation();
        void setnet_radiation(double _net_radiation);
        double getet0();
        void setet0(double _et0);

};
}
