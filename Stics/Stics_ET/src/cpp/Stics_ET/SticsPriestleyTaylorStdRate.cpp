#include "SticsPriestleyTaylorStdRate.h"
using namespace Stics_ET;


SticsPriestleyTaylorStdRate::SticsPriestleyTaylorStdRate() {}

double SticsPriestleyTaylorStdRate::getpotentialEvapotranspiration() { return this->potentialEvapotranspiration; }

void SticsPriestleyTaylorStdRate::setpotentialEvapotranspiration(double _potentialEvapotranspiration) { this->potentialEvapotranspiration = _potentialEvapotranspiration; }