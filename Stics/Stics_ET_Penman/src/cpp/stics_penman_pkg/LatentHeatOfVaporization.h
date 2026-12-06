
#pragma once
#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
#include "SticsPenmanState.h"
#include "SticsPenmanRate.h"
#include "SticsPenmanAuxiliary.h"
#include "SticsPenmanExogenous.h"
namespace stics_penman_pkg {
class LatentHeatOfVaporization
{
    private:
        bool prescribeLatentHeat ;
        double latentHeatPrescribed ;
    public:
        LatentHeatOfVaporization();
        void Calculate_Model(SticsPenmanState &s, SticsPenmanState &s1, SticsPenmanRate &r, SticsPenmanAuxiliary &a, SticsPenmanExogenous &ex);
        bool getprescribeLatentHeat();
        void setprescribeLatentHeat(bool _prescribeLatentHeat);
        double getlatentHeatPrescribed();
        void setlatentHeatPrescribed(double _latentHeatPrescribed);

};
}
