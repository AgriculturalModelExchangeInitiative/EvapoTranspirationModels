#include "SticsPriestleyTaylorRate.h"
using namespace stics_pt_pkg;


SticsPriestleyTaylorRate::SticsPriestleyTaylorRate() {}

double SticsPriestleyTaylorRate::getreferenceEvapotranspiration() { return this->referenceEvapotranspiration; }

void SticsPriestleyTaylorRate::setreferenceEvapotranspiration(double _referenceEvapotranspiration) { this->referenceEvapotranspiration = _referenceEvapotranspiration; }