
#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
#include "SticsPenmanOriginalState.h"
#include "SticsPenmanOriginalRate.h"
#include "SticsPenmanOriginalAuxiliary.h"
#include "SticsPenmanOriginalExogenous.h"
namespace Stics_ET {
class LatentHeatOfVaporization
{
    private:
        bool prescribeLatentHeat ;
        double latentHeatPrescribed ;
    public:
        LatentHeatOfVaporization();
        void Calculate_Model(SticsPenmanOriginalState &s, SticsPenmanOriginalState &s1, SticsPenmanOriginalRate &r, SticsPenmanOriginalAuxiliary &a, SticsPenmanOriginalExogenous &ex);
        bool getprescribeLatentHeat();
        void setprescribeLatentHeat(bool _prescribeLatentHeat);
        double getlatentHeatPrescribed();
        void setlatentHeatPrescribed(double _latentHeatPrescribed);

};
}
