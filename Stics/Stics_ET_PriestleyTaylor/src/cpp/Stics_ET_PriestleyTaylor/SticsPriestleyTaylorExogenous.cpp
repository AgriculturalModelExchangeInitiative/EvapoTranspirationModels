#include "SticsPriestleyTaylorExogenous.h"
using namespace Stics_ET_PriestleyTaylor;

SticsPriestleyTaylorExogenous::SticsPriestleyTaylorExogenous() {}

double SticsPriestleyTaylorExogenous::getmeanTemperature() { return this->meanTemperature; }
double SticsPriestleyTaylorExogenous::getglobalRadiation() { return this->globalRadiation; }

void SticsPriestleyTaylorExogenous::setmeanTemperature(double _meanTemperature) { this->meanTemperature = _meanTemperature; }
void SticsPriestleyTaylorExogenous::setglobalRadiation(double _globalRadiation) { this->globalRadiation = _globalRadiation; }