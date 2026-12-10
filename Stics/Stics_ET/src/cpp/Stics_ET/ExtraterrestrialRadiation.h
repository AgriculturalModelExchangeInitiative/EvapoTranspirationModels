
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
class ExtraterrestrialRadiation
{
    private:
        double latitude ;
    public:
        ExtraterrestrialRadiation();
        void Calculate_Model(SticsPenmanOriginalState &s, SticsPenmanOriginalState &s1, SticsPenmanOriginalRate &r, SticsPenmanOriginalAuxiliary &a, SticsPenmanOriginalExogenous &ex);
        double getlatitude();
        void setlatitude(double _latitude);

};
}
