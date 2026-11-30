#include "AMEIRefETplusExogenous.h"
using namespace Monica_Reference_Evapotranspiration_plus;

AMEIRefETplusExogenous::AMEIRefETplusExogenous() {}

double AMEIRefETplusExogenous::getglobal_radiation() { return this->global_radiation; }
int AMEIRefETplusExogenous::getjulian_day() { return this->julian_day; }
double AMEIRefETplusExogenous::getsunshine_hours() { return this->sunshine_hours; }
double AMEIRefETplusExogenous::getmax_air_temperature() { return this->max_air_temperature; }
double AMEIRefETplusExogenous::getmin_air_temperature() { return this->min_air_temperature; }
double AMEIRefETplusExogenous::getrelative_humidity() { return this->relative_humidity; }
double AMEIRefETplusExogenous::getmean_air_temperature() { return this->mean_air_temperature; }
double AMEIRefETplusExogenous::getwind_speed() { return this->wind_speed; }
double AMEIRefETplusExogenous::getwind_speed_height() { return this->wind_speed_height; }

void AMEIRefETplusExogenous::setglobal_radiation(double _global_radiation) { this->global_radiation = _global_radiation; }
void AMEIRefETplusExogenous::setjulian_day(int _julian_day) { this->julian_day = _julian_day; }
void AMEIRefETplusExogenous::setsunshine_hours(double _sunshine_hours) { this->sunshine_hours = _sunshine_hours; }
void AMEIRefETplusExogenous::setmax_air_temperature(double _max_air_temperature) { this->max_air_temperature = _max_air_temperature; }
void AMEIRefETplusExogenous::setmin_air_temperature(double _min_air_temperature) { this->min_air_temperature = _min_air_temperature; }
void AMEIRefETplusExogenous::setrelative_humidity(double _relative_humidity) { this->relative_humidity = _relative_humidity; }
void AMEIRefETplusExogenous::setmean_air_temperature(double _mean_air_temperature) { this->mean_air_temperature = _mean_air_temperature; }
void AMEIRefETplusExogenous::setwind_speed(double _wind_speed) { this->wind_speed = _wind_speed; }
void AMEIRefETplusExogenous::setwind_speed_height(double _wind_speed_height) { this->wind_speed_height = _wind_speed_height; }