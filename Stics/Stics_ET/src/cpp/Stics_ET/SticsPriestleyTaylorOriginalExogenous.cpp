#include "SticsPriestleyTaylorOriginalExogenous.h"
using namespace Stics_ET;

SticsPriestleyTaylorOriginalExogenous::SticsPriestleyTaylorOriginalExogenous() {}

double SticsPriestleyTaylorOriginalExogenous::getmeanTemperature() { return this->meanTemperature; }
double SticsPriestleyTaylorOriginalExogenous::getglobalRadiation() { return this->globalRadiation; }

void SticsPriestleyTaylorOriginalExogenous::setmeanTemperature(double _meanTemperature) { this->meanTemperature = _meanTemperature; }
void SticsPriestleyTaylorOriginalExogenous::setglobalRadiation(double _globalRadiation) { this->globalRadiation = _globalRadiation; }