#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Monica_Reference_Evapotranspiration_plus {
class AMEIRefETPlusExogenous
{
    private:
        double global_radiation ;
        int julian_day ;
        double sunshine_hours ;
        double max_air_temperature ;
        double min_air_temperature ;
        double relative_humidity ;
        double mean_air_temperature ;
        double wind_speed ;
        double wind_speed_height ;
    public:
        AMEIRefETPlusExogenous();
        double getglobal_radiation();
        void setglobal_radiation(double _global_radiation);
        int getjulian_day();
        void setjulian_day(int _julian_day);
        double getsunshine_hours();
        void setsunshine_hours(double _sunshine_hours);
        double getmax_air_temperature();
        void setmax_air_temperature(double _max_air_temperature);
        double getmin_air_temperature();
        void setmin_air_temperature(double _min_air_temperature);
        double getrelative_humidity();
        void setrelative_humidity(double _relative_humidity);
        double getmean_air_temperature();
        void setmean_air_temperature(double _mean_air_temperature);
        double getwind_speed();
        void setwind_speed(double _wind_speed);
        double getwind_speed_height();
        void setwind_speed_height(double _wind_speed_height);

};
}
