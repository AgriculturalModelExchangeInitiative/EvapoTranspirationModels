#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Stics_ET {
class SticsPenmanOriginalExogenous
{
    private:
        double meanTemperature ;
        double vapourPressure ;
        int dayOfYear ;
        double globalRadiation ;
        double windSpeed ;
    public:
        SticsPenmanOriginalExogenous();
        double getmeanTemperature();
        void setmeanTemperature(double _meanTemperature);
        double getvapourPressure();
        void setvapourPressure(double _vapourPressure);
        int getdayOfYear();
        void setdayOfYear(int _dayOfYear);
        double getglobalRadiation();
        void setglobalRadiation(double _globalRadiation);
        double getwindSpeed();
        void setwindSpeed(double _windSpeed);

};
}
