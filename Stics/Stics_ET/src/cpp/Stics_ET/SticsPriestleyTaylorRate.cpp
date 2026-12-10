#include "SticsPriestleyTaylorRate.h"
using namespace Stics_ET;


SticsPriestleyTaylorRate::SticsPriestleyTaylorRate() {}

double SticsPriestleyTaylorRate::getpotentialEvapotranspiration() { return this->potentialEvapotranspiration; }

void SticsPriestleyTaylorRate::setpotentialEvapotranspiration(double _potentialEvapotranspiration) { this->potentialEvapotranspiration = _potentialEvapotranspiration; }