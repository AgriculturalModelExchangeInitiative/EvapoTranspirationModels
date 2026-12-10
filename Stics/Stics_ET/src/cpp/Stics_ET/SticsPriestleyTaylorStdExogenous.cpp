#include "SticsPriestleyTaylorStdExogenous.h"
using namespace Stics_ET;

SticsPriestleyTaylorStdExogenous::SticsPriestleyTaylorStdExogenous() {}

double SticsPriestleyTaylorStdExogenous::getnetRadiation() { return this->netRadiation; }

void SticsPriestleyTaylorStdExogenous::setnetRadiation(double _netRadiation) { this->netRadiation = _netRadiation; }