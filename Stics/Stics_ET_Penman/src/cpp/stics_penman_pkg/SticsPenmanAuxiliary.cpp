#include "SticsPenmanAuxiliary.h"
using namespace stics_penman_pkg;

SticsPenmanAuxiliary::SticsPenmanAuxiliary() {}

double SticsPenmanAuxiliary::getpsychrometricConstant() { return this->psychrometricConstant; }
double SticsPenmanAuxiliary::getslopeVapourPressure() { return this->slopeVapourPressure; }
double SticsPenmanAuxiliary::getsaturationDeficit() { return this->saturationDeficit; }
double SticsPenmanAuxiliary::getsaturationVapourPressure() { return this->saturationVapourPressure; }
double SticsPenmanAuxiliary::getlatentHeat() { return this->latentHeat; }
double SticsPenmanAuxiliary::getextraterrestrialRadiation() { return this->extraterrestrialRadiation; }
double SticsPenmanAuxiliary::getsolarDeclination() { return this->solarDeclination; }
double SticsPenmanAuxiliary::getinsolationFraction() { return this->insolationFraction; }
double SticsPenmanAuxiliary::getnetLongwaveRadiation() { return this->netLongwaveRadiation; }
double SticsPenmanAuxiliary::getnetRadiation() { return this->netRadiation; }

void SticsPenmanAuxiliary::setpsychrometricConstant(double _psychrometricConstant) { this->psychrometricConstant = _psychrometricConstant; }
void SticsPenmanAuxiliary::setslopeVapourPressure(double _slopeVapourPressure) { this->slopeVapourPressure = _slopeVapourPressure; }
void SticsPenmanAuxiliary::setsaturationDeficit(double _saturationDeficit) { this->saturationDeficit = _saturationDeficit; }
void SticsPenmanAuxiliary::setsaturationVapourPressure(double _saturationVapourPressure) { this->saturationVapourPressure = _saturationVapourPressure; }
void SticsPenmanAuxiliary::setlatentHeat(double _latentHeat) { this->latentHeat = _latentHeat; }
void SticsPenmanAuxiliary::setextraterrestrialRadiation(double _extraterrestrialRadiation) { this->extraterrestrialRadiation = _extraterrestrialRadiation; }
void SticsPenmanAuxiliary::setsolarDeclination(double _solarDeclination) { this->solarDeclination = _solarDeclination; }
void SticsPenmanAuxiliary::setinsolationFraction(double _insolationFraction) { this->insolationFraction = _insolationFraction; }
void SticsPenmanAuxiliary::setnetLongwaveRadiation(double _netLongwaveRadiation) { this->netLongwaveRadiation = _netLongwaveRadiation; }
void SticsPenmanAuxiliary::setnetRadiation(double _netRadiation) { this->netRadiation = _netRadiation; }