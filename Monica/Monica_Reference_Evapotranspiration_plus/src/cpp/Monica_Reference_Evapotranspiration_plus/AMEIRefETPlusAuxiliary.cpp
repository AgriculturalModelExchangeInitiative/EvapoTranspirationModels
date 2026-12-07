#include "AMEIRefETPlusAuxiliary.h"
using namespace Monica_Reference_Evapotranspiration_plus;


AMEIRefETPlusAuxiliary::AMEIRefETPlusAuxiliary() {}

double AMEIRefETPlusAuxiliary::getstomata_resistance() { return this->stomata_resistance; }
double AMEIRefETPlusAuxiliary::getdeclination() { return this->declination; }
double AMEIRefETPlusAuxiliary::getastronomic_daylength() { return this->astronomic_daylength; }
double AMEIRefETPlusAuxiliary::geteffective_daylength() { return this->effective_daylength; }
double AMEIRefETPlusAuxiliary::getphotoperiodic_daylength() { return this->photoperiodic_daylength; }
double AMEIRefETPlusAuxiliary::getactual_global_radiation() { return this->actual_global_radiation; }
double AMEIRefETPlusAuxiliary::getclear_day_radiation() { return this->clear_day_radiation; }
double AMEIRefETPlusAuxiliary::getovercast_day_radiation() { return this->overcast_day_radiation; }
double AMEIRefETPlusAuxiliary::getphot_act_radiation_mean() { return this->phot_act_radiation_mean; }
double AMEIRefETPlusAuxiliary::getreference_evapotranspiration() { return this->reference_evapotranspiration; }
double AMEIRefETPlusAuxiliary::getextraterrestrial_radiation() { return this->extraterrestrial_radiation; }
double AMEIRefETPlusAuxiliary::getsaturated_vapor_pressure() { return this->saturated_vapor_pressure; }
double AMEIRefETPlusAuxiliary::getvapor_pressure() { return this->vapor_pressure; }
double AMEIRefETPlusAuxiliary::getnet_radiation() { return this->net_radiation; }
double AMEIRefETPlusAuxiliary::getsaturation_vapor_pressure_deficit() { return this->saturation_vapor_pressure_deficit; }

void AMEIRefETPlusAuxiliary::setstomata_resistance(double _stomata_resistance) { this->stomata_resistance = _stomata_resistance; }
void AMEIRefETPlusAuxiliary::setdeclination(double _declination) { this->declination = _declination; }
void AMEIRefETPlusAuxiliary::setastronomic_daylength(double _astronomic_daylength) { this->astronomic_daylength = _astronomic_daylength; }
void AMEIRefETPlusAuxiliary::seteffective_daylength(double _effective_daylength) { this->effective_daylength = _effective_daylength; }
void AMEIRefETPlusAuxiliary::setphotoperiodic_daylength(double _photoperiodic_daylength) { this->photoperiodic_daylength = _photoperiodic_daylength; }
void AMEIRefETPlusAuxiliary::setactual_global_radiation(double _actual_global_radiation) { this->actual_global_radiation = _actual_global_radiation; }
void AMEIRefETPlusAuxiliary::setclear_day_radiation(double _clear_day_radiation) { this->clear_day_radiation = _clear_day_radiation; }
void AMEIRefETPlusAuxiliary::setovercast_day_radiation(double _overcast_day_radiation) { this->overcast_day_radiation = _overcast_day_radiation; }
void AMEIRefETPlusAuxiliary::setphot_act_radiation_mean(double _phot_act_radiation_mean) { this->phot_act_radiation_mean = _phot_act_radiation_mean; }
void AMEIRefETPlusAuxiliary::setreference_evapotranspiration(double _reference_evapotranspiration) { this->reference_evapotranspiration = _reference_evapotranspiration; }
void AMEIRefETPlusAuxiliary::setextraterrestrial_radiation(double _extraterrestrial_radiation) { this->extraterrestrial_radiation = _extraterrestrial_radiation; }
void AMEIRefETPlusAuxiliary::setsaturated_vapor_pressure(double _saturated_vapor_pressure) { this->saturated_vapor_pressure = _saturated_vapor_pressure; }
void AMEIRefETPlusAuxiliary::setvapor_pressure(double _vapor_pressure) { this->vapor_pressure = _vapor_pressure; }
void AMEIRefETPlusAuxiliary::setnet_radiation(double _net_radiation) { this->net_radiation = _net_radiation; }
void AMEIRefETPlusAuxiliary::setsaturation_vapor_pressure_deficit(double _saturation_vapor_pressure_deficit) { this->saturation_vapor_pressure_deficit = _saturation_vapor_pressure_deficit; }