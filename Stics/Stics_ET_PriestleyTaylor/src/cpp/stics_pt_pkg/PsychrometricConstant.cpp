#define _USE_MATH_DEFINES
#include <cmath>
#include <iostream>
#include <vector>
#include <string>
#include <numeric>
#include <algorithm>
#include <array>
#include <map>
#include <set>
#include <tuple>
#include "PsychrometricConstant.h"
namespace stics_pt_pkg {

PsychrometricConstant::PsychrometricConstant() {}
double PsychrometricConstant::getatmosphericPressure() { return this->atmosphericPressure; }
void PsychrometricConstant::setatmosphericPressure(double _atmosphericPressure) { this->atmosphericPressure = _atmosphericPressure; }
void PsychrometricConstant::Calculate_Model(SticsPriestleyTaylorState &s, SticsPriestleyTaylorState &s1, SticsPriestleyTaylorRate &r, SticsPriestleyTaylorAuxiliary &a, SticsPriestleyTaylorExogenous &ex)
{
    //- Name: PsychrometricConstant -Version: 1.0, -Time step: 1
    //- Description:
    //            * Title: Psychrometric constant
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calceeq.f90 l. 26 and utilities/climate/calpenman.f90 l. 52 (gamma = 0.65 * P_patm / 1000, written identically in both)
    //            * Institution: INRAE
    //            * ExtendedDescription: None
    //            * ShortDescription: None
    //- inputs:
    //            * name: atmosphericPressure
    //                          ** description : atmospheric pressure at the altitude of the simulation; STICS station parameter P_patm
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 500
    //                          ** max : 1100
    //                          ** default : 1000.0
    //                          ** unit : mbar
    //                          ** uri : https://github.com/SticsRPacks
    //- outputs:
    //            * name: psychrometricConstant
    //                          ** description : psychrometric constant; STICS gamma
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : 0
    //                          ** max : 1
    //                          ** unit : mbar degC-1
    //                          ** uri : https://github.com/SticsRPacks
    double psychrometricConstant;
    psychrometricConstant = 0.65 * atmosphericPressure / 1000.0;
    a.setpsychrometricConstant(psychrometricConstant);
}
}
