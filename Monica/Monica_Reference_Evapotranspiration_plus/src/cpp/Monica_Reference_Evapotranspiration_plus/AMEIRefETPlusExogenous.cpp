#include "AMEIRefETPlusExogenous.h"
using namespace Monica_Reference_Evapotranspiration_plus;

AMEIRefETPlusExogenous::AMEIRefETPlusExogenous() {}

double AMEIRefETPlusExogenous::getglobal_radiation() { return this->global_radiation; }
int AMEIRefETPlusExogenous::getjulian_day() { return this->julian_day; }
double AMEIRefETPlusExogenous::getsunshine_hours() { return this->sunshine_hours; }
double AMEIRefETPlusExogenous::getmax_air_temperature() { return this->max_air_temperature; }
double AMEIRefETPlusExogenous::getmin_air_temperature() { return this->min_air_temperature; }
double AMEIRefETPlusExogenous::getrelative_humidity() { return this->relative_humidity; }
double AMEIRefETPlusExogenous::getmean_air_temperature() { return this->mean_air_temperature; }
double AMEIRefETPlusExogenous::getwind_speed() { return this->wind_speed; }
double AMEIRefETPlusExogenous::getwind_speed_height() { return this->wind_speed_height; }

void AMEIRefETPlusExogenous::setglobal_radiation(double _global_radiation) { this->global_radiation = _global_radiation; }
void AMEIRefETPlusExogenous::setjulian_day(int _julian_day) { this->julian_day = _julian_day; }
void AMEIRefETPlusExogenous::setsunshine_hours(double _sunshine_hours) { this->sunshine_hours = _sunshine_hours; }
void AMEIRefETPlusExogenous::setmax_air_temperature(double _max_air_temperature) { this->max_air_temperature = _max_air_temperature; }
void AMEIRefETPlusExogenous::setmin_air_temperature(double _min_air_temperature) { this->min_air_temperature = _min_air_temperature; }
void AMEIRefETPlusExogenous::setrelative_humidity(double _relative_humidity) { this->relative_humidity = _relative_humidity; }
void AMEIRefETPlusExogenous::setmean_air_temperature(double _mean_air_temperature) { this->mean_air_temperature = _mean_air_temperature; }
void AMEIRefETPlusExogenous::setwind_speed(double _wind_speed) { this->wind_speed = _wind_speed; }
void AMEIRefETPlusExogenous::setwind_speed_height(double _wind_speed_height) { this->wind_speed_height = _wind_speed_height; }