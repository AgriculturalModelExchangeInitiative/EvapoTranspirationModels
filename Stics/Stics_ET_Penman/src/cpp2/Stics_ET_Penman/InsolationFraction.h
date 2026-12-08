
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
namespace Stics_ET_Penman {
class InsolationFraction
{
private:
    double angstromA{0.18};
    double angstromB{0.62};
public:
    InsolationFraction();

    void Calculate_Model(SticsPenmanState &s, SticsPenmanState &s1, SticsPenmanRate &r, SticsPenmanAuxiliary &a, SticsPenmanExogenous &ex);

    double getangstromA();
    void setangstromA(double _angstromA);

    double getangstromB();
    void setangstromB(double _angstromB);
};
}