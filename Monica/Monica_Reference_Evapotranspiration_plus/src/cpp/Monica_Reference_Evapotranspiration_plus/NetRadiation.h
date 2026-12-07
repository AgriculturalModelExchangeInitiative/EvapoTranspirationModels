
#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
#include "AMEIRefETPlusState.h"
#include "AMEIRefETPlusRate.h"
#include "AMEIRefETPlusAuxiliary.h"
#include "AMEIRefETPlusExogenous.h"
namespace Monica_Reference_Evapotranspiration_plus {
class NetRadiation
{
    private:
        double height_nn ;
        double reference_albedo ;
    public:
        NetRadiation();
        void Calculate_Model(AMEIRefETPlusState &s, AMEIRefETPlusState &s1, AMEIRefETPlusRate &r, AMEIRefETPlusAuxiliary &a, AMEIRefETPlusExogenous &ex);
        double getheight_nn();
        void setheight_nn(double _height_nn);
        double getreference_albedo();
        void setreference_albedo(double _reference_albedo);

};
}
