#include "EvapotranspirationAuxiliary.h"
using namespace Monica_Evapotranspiration;


EvapotranspirationAuxiliary::EvapotranspirationAuxiliary() {}

bool EvapotranspirationAuxiliary::getuse_external_vapor_pressure() { return this->use_external_vapor_pressure; }
double EvapotranspirationAuxiliary::getexternal_vapor_pressure() { return this->external_vapor_pressure; }
bool EvapotranspirationAuxiliary::getcalc_stomata_resistance() { return this->calc_stomata_resistance; }
double EvapotranspirationAuxiliary::getfixed_stomata_resistance() { return this->fixed_stomata_resistance; }
double EvapotranspirationAuxiliary::getgross_photosynthesis_reference_mol() { return this->gross_photosynthesis_reference_mol; }
bool EvapotranspirationAuxiliary::getuse_external_et0() { return this->use_external_et0; }
double EvapotranspirationAuxiliary::getexternal_et0() { return this->external_et0; }
double EvapotranspirationAuxiliary::getdeclination() { return this->declination; }
double EvapotranspirationAuxiliary::getastronomic_daylength() { return this->astronomic_daylength; }
double EvapotranspirationAuxiliary::geteffective_daylength() { return this->effective_daylength; }
double EvapotranspirationAuxiliary::getphotoperiodic_daylength() { return this->photoperiodic_daylength; }
double EvapotranspirationAuxiliary::getactual_global_radiation() { return this->actual_global_radiation; }
double EvapotranspirationAuxiliary::getextraterrestrial_radiation() { return this->extraterrestrial_radiation; }
double EvapotranspirationAuxiliary::getclear_day_radiation() { return this->clear_day_radiation; }
double EvapotranspirationAuxiliary::getovercast_day_radiation() { return this->overcast_day_radiation; }
double EvapotranspirationAuxiliary::getphot_act_radiation_mean() { return this->phot_act_radiation_mean; }
double EvapotranspirationAuxiliary::getreference_evapotranspiration() { return this->reference_evapotranspiration; }
double EvapotranspirationAuxiliary::getpotential_evapotranspiration() { return this->potential_evapotranspiration; }
double EvapotranspirationAuxiliary::getevaporated_from_surface() { return this->evaporated_from_surface; }
double EvapotranspirationAuxiliary::getactual_evaporation() { return this->actual_evaporation; }
double EvapotranspirationAuxiliary::getactual_transpiration() { return this->actual_transpiration; }
double EvapotranspirationAuxiliary::getactual_evapotranspiration() { return this->actual_evapotranspiration; }
std::vector<double> & EvapotranspirationAuxiliary::getevaporation() { return this->evaporation; }
std::vector<double> & EvapotranspirationAuxiliary::gettranspiration() { return this->transpiration; }
std::vector<double> & EvapotranspirationAuxiliary::getevapotranspiration() { return this->evapotranspiration; }
double EvapotranspirationAuxiliary::getvapor_pressure() { return this->vapor_pressure; }
double EvapotranspirationAuxiliary::getinternal_vapor_pressure() { return this->internal_vapor_pressure; }
double EvapotranspirationAuxiliary::getinternal_et0() { return this->internal_et0; }
double EvapotranspirationAuxiliary::getsaturated_vapor_pressure() { return this->saturated_vapor_pressure; }
double EvapotranspirationAuxiliary::getsaturation_vapor_pressure_deficit() { return this->saturation_vapor_pressure_deficit; }
double EvapotranspirationAuxiliary::getstomata_resistance() { return this->stomata_resistance; }
double EvapotranspirationAuxiliary::getcalculated_stomata_resistance() { return this->calculated_stomata_resistance; }
double EvapotranspirationAuxiliary::getnet_radiation() { return this->net_radiation; }
double EvapotranspirationAuxiliary::getet0() { return this->et0; }

void EvapotranspirationAuxiliary::setuse_external_vapor_pressure(bool _use_external_vapor_pressure) { this->use_external_vapor_pressure = _use_external_vapor_pressure; }
void EvapotranspirationAuxiliary::setexternal_vapor_pressure(double _external_vapor_pressure) { this->external_vapor_pressure = _external_vapor_pressure; }
void EvapotranspirationAuxiliary::setcalc_stomata_resistance(bool _calc_stomata_resistance) { this->calc_stomata_resistance = _calc_stomata_resistance; }
void EvapotranspirationAuxiliary::setfixed_stomata_resistance(double _fixed_stomata_resistance) { this->fixed_stomata_resistance = _fixed_stomata_resistance; }
void EvapotranspirationAuxiliary::setgross_photosynthesis_reference_mol(double _gross_photosynthesis_reference_mol) { this->gross_photosynthesis_reference_mol = _gross_photosynthesis_reference_mol; }
void EvapotranspirationAuxiliary::setuse_external_et0(bool _use_external_et0) { this->use_external_et0 = _use_external_et0; }
void EvapotranspirationAuxiliary::setexternal_et0(double _external_et0) { this->external_et0 = _external_et0; }
void EvapotranspirationAuxiliary::setdeclination(double _declination) { this->declination = _declination; }
void EvapotranspirationAuxiliary::setastronomic_daylength(double _astronomic_daylength) { this->astronomic_daylength = _astronomic_daylength; }
void EvapotranspirationAuxiliary::seteffective_daylength(double _effective_daylength) { this->effective_daylength = _effective_daylength; }
void EvapotranspirationAuxiliary::setphotoperiodic_daylength(double _photoperiodic_daylength) { this->photoperiodic_daylength = _photoperiodic_daylength; }
void EvapotranspirationAuxiliary::setactual_global_radiation(double _actual_global_radiation) { this->actual_global_radiation = _actual_global_radiation; }
void EvapotranspirationAuxiliary::setextraterrestrial_radiation(double _extraterrestrial_radiation) { this->extraterrestrial_radiation = _extraterrestrial_radiation; }
void EvapotranspirationAuxiliary::setclear_day_radiation(double _clear_day_radiation) { this->clear_day_radiation = _clear_day_radiation; }
void EvapotranspirationAuxiliary::setovercast_day_radiation(double _overcast_day_radiation) { this->overcast_day_radiation = _overcast_day_radiation; }
void EvapotranspirationAuxiliary::setphot_act_radiation_mean(double _phot_act_radiation_mean) { this->phot_act_radiation_mean = _phot_act_radiation_mean; }
void EvapotranspirationAuxiliary::setreference_evapotranspiration(double _reference_evapotranspiration) { this->reference_evapotranspiration = _reference_evapotranspiration; }
void EvapotranspirationAuxiliary::setpotential_evapotranspiration(double _potential_evapotranspiration) { this->potential_evapotranspiration = _potential_evapotranspiration; }
void EvapotranspirationAuxiliary::setevaporated_from_surface(double _evaporated_from_surface) { this->evaporated_from_surface = _evaporated_from_surface; }
void EvapotranspirationAuxiliary::setactual_evaporation(double _actual_evaporation) { this->actual_evaporation = _actual_evaporation; }
void EvapotranspirationAuxiliary::setactual_transpiration(double _actual_transpiration) { this->actual_transpiration = _actual_transpiration; }
void EvapotranspirationAuxiliary::setactual_evapotranspiration(double _actual_evapotranspiration) { this->actual_evapotranspiration = _actual_evapotranspiration; }
void EvapotranspirationAuxiliary::setevaporation(std::vector<double> const &_evaporation){
    this->evaporation = _evaporation;
}
void EvapotranspirationAuxiliary::settranspiration(std::vector<double> const &_transpiration){
    this->transpiration = _transpiration;
}
void EvapotranspirationAuxiliary::setevapotranspiration(std::vector<double> const &_evapotranspiration){
    this->evapotranspiration = _evapotranspiration;
}
void EvapotranspirationAuxiliary::setvapor_pressure(double _vapor_pressure) { this->vapor_pressure = _vapor_pressure; }
void EvapotranspirationAuxiliary::setinternal_vapor_pressure(double _internal_vapor_pressure) { this->internal_vapor_pressure = _internal_vapor_pressure; }
void EvapotranspirationAuxiliary::setinternal_et0(double _internal_et0) { this->internal_et0 = _internal_et0; }
void EvapotranspirationAuxiliary::setsaturated_vapor_pressure(double _saturated_vapor_pressure) { this->saturated_vapor_pressure = _saturated_vapor_pressure; }
void EvapotranspirationAuxiliary::setsaturation_vapor_pressure_deficit(double _saturation_vapor_pressure_deficit) { this->saturation_vapor_pressure_deficit = _saturation_vapor_pressure_deficit; }
void EvapotranspirationAuxiliary::setstomata_resistance(double _stomata_resistance) { this->stomata_resistance = _stomata_resistance; }
void EvapotranspirationAuxiliary::setcalculated_stomata_resistance(double _calculated_stomata_resistance) { this->calculated_stomata_resistance = _calculated_stomata_resistance; }
void EvapotranspirationAuxiliary::setnet_radiation(double _net_radiation) { this->net_radiation = _net_radiation; }
void EvapotranspirationAuxiliary::setet0(double _et0) { this->et0 = _et0; }