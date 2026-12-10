#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Stics_ET {
class SticsPenmanStdExogenous
{
    private:
        double windSpeed ;
    public:
        SticsPenmanStdExogenous();
        double getwindSpeed();
        void setwindSpeed(double _windSpeed);

};
}
