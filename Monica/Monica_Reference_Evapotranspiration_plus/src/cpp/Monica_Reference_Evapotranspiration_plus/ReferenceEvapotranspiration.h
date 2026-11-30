
#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
#include "AMEIRefETplusState.h"
#include "AMEIRefETplusRate.h"
#include "AMEIRefETplusAuxiliary.h"
#include "AMEIRefETplusExogenous.h"
namespace Monica_Reference_Evapotranspiration_plus {
class ReferenceEvapotranspiration
{
    private:
        double height_nn ;
        double latent_heat_of_vaporization ;
    public:
        ReferenceEvapotranspiration();
        void Calculate_Model(AMEIRefETplusState &s, AMEIRefETplusState &s1, AMEIRefETplusRate &r, AMEIRefETplusAuxiliary &a, AMEIRefETplusExogenous &ex);
        double getheight_nn();
        void setheight_nn(double _height_nn);
        double getlatent_heat_of_vaporization();
        void setlatent_heat_of_vaporization(double _latent_heat_of_vaporization);

};
}
