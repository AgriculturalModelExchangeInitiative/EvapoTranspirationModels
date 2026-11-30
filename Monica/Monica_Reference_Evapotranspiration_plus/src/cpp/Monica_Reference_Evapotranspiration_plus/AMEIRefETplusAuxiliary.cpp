#include "AMEIRefETplusAuxiliary.h"
using namespace Monica_Reference_Evapotranspiration_plus;


AMEIRefETplusAuxiliary::AMEIRefETplusAuxiliary() {}

double AMEIRefETplusAuxiliary::getstomata_resistance() { return this->stomata_resistance; }
double AMEIRefETplusAuxiliary::getdeclination() { return this->declination; }
double AMEIRefETplusAuxiliary::getastronomic_daylength() { return this->astronomic_daylength; }
double AMEIRefETplusAuxiliary::geteffective_daylength() { return this->effective_daylength; }
double AMEIRefETplusAuxiliary::getphotoperiodic_daylength() { return this->photoperiodic_daylength; }
double AMEIRefETplusAuxiliary::getactual_global_radiation() { return this->actual_global_radiation; }
double AMEIRefETplusAuxiliary::getclear_day_radiation() { return this->clear_day_radiation; }
double AMEIRefETplusAuxiliary::getovercast_day_radiation() { return this->overcast_day_radiation; }
double AMEIRefETplusAuxiliary::getphot_act_radiation_mean() { return this->phot_act_radiation_mean; }
double AMEIRefETplusAuxiliary::getreference_evapotranspiration() { return this->reference_evapotranspiration; }
double AMEIRefETplusAuxiliary::getextraterrestrial_radiation() { return this->extraterrestrial_radiation; }
double AMEIRefETplusAuxiliary::getsaturated_vapor_pressure() { return this->saturated_vapor_pressure; }
double AMEIRefETplusAuxiliary::getvapor_pressure() { return this->vapor_pressure; }
double AMEIRefETplusAuxiliary::getnet_radiation() { return this->net_radiation; }
double AMEIRefETplusAuxiliary::getsaturation_vapor_pressure_deficit() { return this->saturation_vapor_pressure_deficit; }

void AMEIRefETplusAuxiliary::setstomata_resistance(double _stomata_resistance) { this->stomata_resistance = _stomata_resistance; }
void AMEIRefETplusAuxiliary::setdeclination(double _declination) { this->declination = _declination; }
void AMEIRefETplusAuxiliary::setastronomic_daylength(double _astronomic_daylength) { this->astronomic_daylength = _astronomic_daylength; }
void AMEIRefETplusAuxiliary::seteffective_daylength(double _effective_daylength) { this->effective_daylength = _effective_daylength; }
void AMEIRefETplusAuxiliary::setphotoperiodic_daylength(double _photoperiodic_daylength) { this->photoperiodic_daylength = _photoperiodic_daylength; }
void AMEIRefETplusAuxiliary::setactual_global_radiation(double _actual_global_radiation) { this->actual_global_radiation = _actual_global_radiation; }
void AMEIRefETplusAuxiliary::setclear_day_radiation(double _clear_day_radiation) { this->clear_day_radiation = _clear_day_radiation; }
void AMEIRefETplusAuxiliary::setovercast_day_radiation(double _overcast_day_radiation) { this->overcast_day_radiation = _overcast_day_radiation; }
void AMEIRefETplusAuxiliary::setphot_act_radiation_mean(double _phot_act_radiation_mean) { this->phot_act_radiation_mean = _phot_act_radiation_mean; }
void AMEIRefETplusAuxiliary::setreference_evapotranspiration(double _reference_evapotranspiration) { this->reference_evapotranspiration = _reference_evapotranspiration; }
void AMEIRefETplusAuxiliary::setextraterrestrial_radiation(double _extraterrestrial_radiation) { this->extraterrestrial_radiation = _extraterrestrial_radiation; }
void AMEIRefETplusAuxiliary::setsaturated_vapor_pressure(double _saturated_vapor_pressure) { this->saturated_vapor_pressure = _saturated_vapor_pressure; }
void AMEIRefETplusAuxiliary::setvapor_pressure(double _vapor_pressure) { this->vapor_pressure = _vapor_pressure; }
void AMEIRefETplusAuxiliary::setnet_radiation(double _net_radiation) { this->net_radiation = _net_radiation; }
void AMEIRefETplusAuxiliary::setsaturation_vapor_pressure_deficit(double _saturation_vapor_pressure_deficit) { this->saturation_vapor_pressure_deficit = _saturation_vapor_pressure_deficit; }