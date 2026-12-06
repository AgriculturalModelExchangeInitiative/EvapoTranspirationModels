#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
namespace stics_pt_pkg {
class SticsPriestleyTaylorRate
{
    private:
        double referenceEvapotranspiration ;
    public:
        SticsPriestleyTaylorRate();
        double getreferenceEvapotranspiration();
        void setreferenceEvapotranspiration(double _referenceEvapotranspiration);

};
}
