#include "SticsPenmanOriginalExogenous.h"
using namespace Stics_ET;

SticsPenmanOriginalExogenous::SticsPenmanOriginalExogenous() {}

double SticsPenmanOriginalExogenous::getmeanTemperature() { return this->meanTemperature; }
double SticsPenmanOriginalExogenous::getvapourPressure() { return this->vapourPressure; }
int SticsPenmanOriginalExogenous::getdayOfYear() { return this->dayOfYear; }
double SticsPenmanOriginalExogenous::getglobalRadiation() { return this->globalRadiation; }
double SticsPenmanOriginalExogenous::getwindSpeed() { return this->windSpeed; }

void SticsPenmanOriginalExogenous::setmeanTemperature(double _meanTemperature) { this->meanTemperature = _meanTemperature; }
void SticsPenmanOriginalExogenous::setvapourPressure(double _vapourPressure) { this->vapourPressure = _vapourPressure; }
void SticsPenmanOriginalExogenous::setdayOfYear(int _dayOfYear) { this->dayOfYear = _dayOfYear; }
void SticsPenmanOriginalExogenous::setglobalRadiation(double _globalRadiation) { this->globalRadiation = _globalRadiation; }
void SticsPenmanOriginalExogenous::setwindSpeed(double _windSpeed) { this->windSpeed = _windSpeed; }