#include "SticsPenmanRate.h"
using namespace Stics_ET_Penman;


SticsPenmanRate::SticsPenmanRate() {}

double SticsPenmanRate::getpotentialEvapotranspiration() { return this->potentialEvapotranspiration; }

void SticsPenmanRate::setpotentialEvapotranspiration(double _potentialEvapotranspiration) { this->potentialEvapotranspiration = _potentialEvapotranspiration; }