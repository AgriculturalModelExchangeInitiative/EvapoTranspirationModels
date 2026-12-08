#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Stics_ET_PriestleyTaylor {
class SticsPriestleyTaylorExogenous
{
    private:
        double meanTemperature ;
        double globalRadiation ;
    public:
        SticsPriestleyTaylorExogenous();
        double getmeanTemperature();
        void setmeanTemperature(double _meanTemperature);
        double getglobalRadiation();
        void setglobalRadiation(double _globalRadiation);

};
}
