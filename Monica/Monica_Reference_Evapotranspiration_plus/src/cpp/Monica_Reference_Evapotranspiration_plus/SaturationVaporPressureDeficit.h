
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
class SaturationVaporPressureDeficit
{
    private:
    public:
        SaturationVaporPressureDeficit();
        void Calculate_Model(AMEIRefETplusState &s, AMEIRefETplusState &s1, AMEIRefETplusRate &r, AMEIRefETplusAuxiliary &a, AMEIRefETplusExogenous &ex);

};
}
