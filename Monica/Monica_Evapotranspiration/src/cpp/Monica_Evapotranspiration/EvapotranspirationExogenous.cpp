#include "EvapotranspirationExogenous.h"
using namespace Monica_Evapotranspiration;

EvapotranspirationExogenous::EvapotranspirationExogenous() {}

double EvapotranspirationExogenous::getglobal_radiation() { return this->global_radiation; }
int EvapotranspirationExogenous::getjulian_day() { return this->julian_day; }
double EvapotranspirationExogenous::getsunshine_hours() { return this->sunshine_hours; }
double EvapotranspirationExogenous::getmax_air_temperature() { return this->max_air_temperature; }
double EvapotranspirationExogenous::getmin_air_temperature() { return this->min_air_temperature; }
double EvapotranspirationExogenous::getrelative_humidity() { return this->relative_humidity; }
double EvapotranspirationExogenous::getatmospheric_co2_concentration() { return this->atmospheric_co2_concentration; }
double EvapotranspirationExogenous::getmean_air_temperature() { return this->mean_air_temperature; }
double EvapotranspirationExogenous::getwind_speed() { return this->wind_speed; }
double EvapotranspirationExogenous::getwind_speed_height() { return this->wind_speed_height; }
double EvapotranspirationExogenous::getkc_factor() { return this->kc_factor; }
int EvapotranspirationExogenous::getdevelopmental_stage() { return this->developmental_stage; }
double EvapotranspirationExogenous::getcrop_remaining_evapotranspiration() { return this->crop_remaining_evapotranspiration; }
bool EvapotranspirationExogenous::gethas_snow_cover() { return this->has_snow_cover; }
std::vector<double> & EvapotranspirationExogenous::getcrop_transpiration() { return this->crop_transpiration; }
double EvapotranspirationExogenous::getcrop_evaporated_from_intercepted() { return this->crop_evaporated_from_intercepted; }
double EvapotranspirationExogenous::getpercentage_soil_coverage() { return this->percentage_soil_coverage; }

void EvapotranspirationExogenous::setglobal_radiation(double _global_radiation) { this->global_radiation = _global_radiation; }
void EvapotranspirationExogenous::setjulian_day(int _julian_day) { this->julian_day = _julian_day; }
void EvapotranspirationExogenous::setsunshine_hours(double _sunshine_hours) { this->sunshine_hours = _sunshine_hours; }
void EvapotranspirationExogenous::setmax_air_temperature(double _max_air_temperature) { this->max_air_temperature = _max_air_temperature; }
void EvapotranspirationExogenous::setmin_air_temperature(double _min_air_temperature) { this->min_air_temperature = _min_air_temperature; }
void EvapotranspirationExogenous::setrelative_humidity(double _relative_humidity) { this->relative_humidity = _relative_humidity; }
void EvapotranspirationExogenous::setatmospheric_co2_concentration(double _atmospheric_co2_concentration) { this->atmospheric_co2_concentration = _atmospheric_co2_concentration; }
void EvapotranspirationExogenous::setmean_air_temperature(double _mean_air_temperature) { this->mean_air_temperature = _mean_air_temperature; }
void EvapotranspirationExogenous::setwind_speed(double _wind_speed) { this->wind_speed = _wind_speed; }
void EvapotranspirationExogenous::setwind_speed_height(double _wind_speed_height) { this->wind_speed_height = _wind_speed_height; }
void EvapotranspirationExogenous::setkc_factor(double _kc_factor) { this->kc_factor = _kc_factor; }
void EvapotranspirationExogenous::setdevelopmental_stage(int _developmental_stage) { this->developmental_stage = _developmental_stage; }
void EvapotranspirationExogenous::setcrop_remaining_evapotranspiration(double _crop_remaining_evapotranspiration) { this->crop_remaining_evapotranspiration = _crop_remaining_evapotranspiration; }
void EvapotranspirationExogenous::sethas_snow_cover(bool _has_snow_cover) { this->has_snow_cover = _has_snow_cover; }
void EvapotranspirationExogenous::setcrop_transpiration(std::vector<double> const &_crop_transpiration){
    this->crop_transpiration = _crop_transpiration;
}
void EvapotranspirationExogenous::setcrop_evaporated_from_intercepted(double _crop_evaporated_from_intercepted) { this->crop_evaporated_from_intercepted = _crop_evaporated_from_intercepted; }
void EvapotranspirationExogenous::setpercentage_soil_coverage(double _percentage_soil_coverage) { this->percentage_soil_coverage = _percentage_soil_coverage; }