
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
class SaturationVaporPressureDeficit
{
    private:
    public:
        SaturationVaporPressureDeficit();
        void Calculate_Model(AMEIRefETPlusState &s, AMEIRefETPlusState &s1, AMEIRefETPlusRate &r, AMEIRefETPlusAuxiliary &a, AMEIRefETPlusExogenous &ex);

};
}
