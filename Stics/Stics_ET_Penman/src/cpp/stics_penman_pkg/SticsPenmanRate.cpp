#include "SticsPenmanRate.h"
using namespace stics_penman_pkg;


SticsPenmanRate::SticsPenmanRate() {}

double SticsPenmanRate::getreferenceEvapotranspiration() { return this->referenceEvapotranspiration; }

void SticsPenmanRate::setreferenceEvapotranspiration(double _referenceEvapotranspiration) { this->referenceEvapotranspiration = _referenceEvapotranspiration; }