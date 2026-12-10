#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Stics_ET {
class SticsPriestleyTaylorOriginalRate
{
    private:
        double potentialEvapotranspiration ;
    public:
        SticsPriestleyTaylorOriginalRate();
        double getpotentialEvapotranspiration();
        void setpotentialEvapotranspiration(double _potentialEvapotranspiration);

};
}
