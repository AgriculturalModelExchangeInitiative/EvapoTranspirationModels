#include "SticsPenmanExogenous.h"
using namespace stics_penman_pkg;

SticsPenmanExogenous::SticsPenmanExogenous() {}

double SticsPenmanExogenous::getmeanTemperature() { return this->meanTemperature; }
double SticsPenmanExogenous::getvapourPressure() { return this->vapourPressure; }
int SticsPenmanExogenous::getdayOfYear() { return this->dayOfYear; }
double SticsPenmanExogenous::getglobalRadiation() { return this->globalRadiation; }
double SticsPenmanExogenous::getwindSpeed() { return this->windSpeed; }

void SticsPenmanExogenous::setmeanTemperature(double _meanTemperature) { this->meanTemperature = _meanTemperature; }
void SticsPenmanExogenous::setvapourPressure(double _vapourPressure) { this->vapourPressure = _vapourPressure; }
void SticsPenmanExogenous::setdayOfYear(int _dayOfYear) { this->dayOfYear = _dayOfYear; }
void SticsPenmanExogenous::setglobalRadiation(double _globalRadiation) { this->globalRadiation = _globalRadiation; }
void SticsPenmanExogenous::setwindSpeed(double _windSpeed) { this->windSpeed = _windSpeed; }