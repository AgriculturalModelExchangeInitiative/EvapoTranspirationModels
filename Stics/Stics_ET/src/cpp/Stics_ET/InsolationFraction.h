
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
class InsolationFraction
{
    private:
        double angstromA ;
        double angstromB ;
    public:
        InsolationFraction();
        void Calculate_Model(SticsPenmanOriginalState &s, SticsPenmanOriginalState &s1, SticsPenmanOriginalRate &r, SticsPenmanOriginalAuxiliary &a, SticsPenmanOriginalExogenous &ex);
        double getangstromA();
        void setangstromA(double _angstromA);
        double getangstromB();
        void setangstromB(double _angstromB);

};
}
