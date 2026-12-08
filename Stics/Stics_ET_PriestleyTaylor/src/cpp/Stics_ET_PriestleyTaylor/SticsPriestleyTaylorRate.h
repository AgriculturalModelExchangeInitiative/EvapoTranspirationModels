#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Stics_ET_PriestleyTaylor {
class SticsPriestleyTaylorRate
{
    private:
        double potentialEvapotranspiration ;
    public:
        SticsPriestleyTaylorRate();
        double getpotentialEvapotranspiration();
        void setpotentialEvapotranspiration(double _potentialEvapotranspiration);

};
}
