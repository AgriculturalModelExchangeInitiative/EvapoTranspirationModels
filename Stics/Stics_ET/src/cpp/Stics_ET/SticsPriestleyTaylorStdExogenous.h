#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace Stics_ET {
class SticsPriestleyTaylorStdExogenous
{
    private:
        double netRadiation ;
    public:
        SticsPriestleyTaylorStdExogenous();
        double getnetRadiation();
        void setnetRadiation(double _netRadiation);

};
}
