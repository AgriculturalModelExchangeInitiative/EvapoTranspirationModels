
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
class NetRadiation
{
    private:
        double albedo ;
    public:
        NetRadiation();
        void Calculate_Model(SticsPenmanState &s, SticsPenmanState &s1, SticsPenmanRate &r, SticsPenmanAuxiliary &a, SticsPenmanExogenous &ex);
        double getalbedo();
        void setalbedo(double _albedo);

};
}
