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
#include "InsolationFraction.h"
namespace Stics_ET {

InsolationFraction::InsolationFraction() {}
double InsolationFraction::getangstromA() { return this->angstromA; }
double InsolationFraction::getangstromB() { return this->angstromB; }
void InsolationFraction::setangstromA(double _angstromA) { this->angstromA = _angstromA; }
void InsolationFraction::setangstromB(double _angstromB) { this->angstromB = _angstromB; }
void InsolationFraction::Calculate_Model(SticsPriestleyTaylorStdState &s, SticsPriestleyTaylorStdState &s1, SticsPriestleyTaylorStdRate &r, SticsPriestleyTaylorStdAuxiliary &a, SticsPriestleyTaylorStdExogenous &ex)
{
    //- Name: InsolationFraction -Version: 1.0, -Time step: 1
    //- Description:
    //            * Title: Relative insolation fraction
    //            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    //            * Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 60-62 (fracinsol, with the clamps to 0 and 1)
    //            * Institution: INRAE
    //            * ExtendedDescription: Relative insolation fraction, dimensionless, the share of the day during which the sun was not obscured, inverted from the measured global radiation: fracinsol = (Rg / Rg_extra - 0.18) / 0.62, then clipped to [0, 1] (utilities/climate/calpenman.f90 l. 60-62). The two literals are the Angstrom-Prescott coefficients, a = 0.18 and a + b = 0.80, and STICS hard-codes them; they are exposed here as the inputs angstromA and angstromB, defaulting to those values, because they are site-dependent calibration constants and the AgMIP ET2 comparison may need them changed. The clipping is not cosmetic: it is active on very overcast days, where the raw ratio falls below 0.18, and on days when the measured radiation exceeds the clear-sky estimate, which happens near the equinoxes and under broken cloud. This quantity feeds only the net longwave term, so the clipping bounds rather than distorts the resulting ET.
    //            * ShortDescription: Relative insolation fraction from the Angstrom-Prescott relationship, clipped to [0, 1], as STICS computes it in calpenman.f90.
    //- inputs:
    //            * name: globalRadiation
    //                          ** description : global incident shortwave radiation; STICS trg, protocol SRAD
    //                          ** inputtype : variable
    //                          ** variablecategory : exogenous
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 50
    //                          ** default : 10.0
    //                          ** unit : MJ m-2 d-1
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: extraterrestrialRadiation
    //                          ** description : daily extraterrestrial radiation; STICS rgex
    //                          ** inputtype : variable
    //                          ** variablecategory : auxiliary
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 60
    //                          ** default : 20.199
    //                          ** unit : MJ m-2 d-1
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: angstromA
    //                          ** description : offset of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 1
    //                          ** default : 0.18
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
    //            * name: angstromB
    //                          ** description : slope of the Angstrom-Prescott relationship; hard-coded in STICS calpenman.f90
    //                          ** inputtype : parameter
    //                          ** parametercategory : constant
    //                          ** datatype : DOUBLE
    //                          ** min : 0
    //                          ** max : 1
    //                          ** default : 0.62
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
    //- outputs:
    //            * name: insolationFraction
    //                          ** description : relative insolation fraction; STICS fracinsol
    //                          ** datatype : DOUBLE
    //                          ** variablecategory : auxiliary
    //                          ** min : 0
    //                          ** max : 1
    //                          ** unit : 
    //                          ** uri : https://github.com/SticsRPacks
    double globalRadiation = ex.getglobalRadiation();
    double extraterrestrialRadiation = a.getextraterrestrialRadiation();
    double insolationFraction;
    insolationFraction = (globalRadiation / extraterrestrialRadiation - angstromA) / angstromB;
    insolationFraction = std::max(insolationFraction, 0.0);
    insolationFraction = std::min(insolationFraction, 1.0);
    a.setinsolationFraction(insolationFraction);
}
}
