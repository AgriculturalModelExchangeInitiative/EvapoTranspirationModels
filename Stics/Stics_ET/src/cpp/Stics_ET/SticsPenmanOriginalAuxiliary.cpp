#include "SticsPenmanOriginalAuxiliary.h"
using namespace Stics_ET;

SticsPenmanOriginalAuxiliary::SticsPenmanOriginalAuxiliary() {}

double SticsPenmanOriginalAuxiliary::getpsychrometricConstant() { return this->psychrometricConstant; }
double SticsPenmanOriginalAuxiliary::getlatentHeat() { return this->latentHeat; }
double SticsPenmanOriginalAuxiliary::getslopeVapourPressure() { return this->slopeVapourPressure; }
double SticsPenmanOriginalAuxiliary::getsaturationDeficit() { return this->saturationDeficit; }
double SticsPenmanOriginalAuxiliary::getsaturationVapourPressure() { return this->saturationVapourPressure; }
double SticsPenmanOriginalAuxiliary::getextraterrestrialRadiation() { return this->extraterrestrialRadiation; }
double SticsPenmanOriginalAuxiliary::getsolarDeclination() { return this->solarDeclination; }
double SticsPenmanOriginalAuxiliary::getinsolationFraction() { return this->insolationFraction; }
double SticsPenmanOriginalAuxiliary::getnetLongwaveRadiation() { return this->netLongwaveRadiation; }
double SticsPenmanOriginalAuxiliary::getnetRadiation() { return this->netRadiation; }

void SticsPenmanOriginalAuxiliary::setpsychrometricConstant(double _psychrometricConstant) { this->psychrometricConstant = _psychrometricConstant; }
void SticsPenmanOriginalAuxiliary::setlatentHeat(double _latentHeat) { this->latentHeat = _latentHeat; }
void SticsPenmanOriginalAuxiliary::setslopeVapourPressure(double _slopeVapourPressure) { this->slopeVapourPressure = _slopeVapourPressure; }
void SticsPenmanOriginalAuxiliary::setsaturationDeficit(double _saturationDeficit) { this->saturationDeficit = _saturationDeficit; }
void SticsPenmanOriginalAuxiliary::setsaturationVapourPressure(double _saturationVapourPressure) { this->saturationVapourPressure = _saturationVapourPressure; }
void SticsPenmanOriginalAuxiliary::setextraterrestrialRadiation(double _extraterrestrialRadiation) { this->extraterrestrialRadiation = _extraterrestrialRadiation; }
void SticsPenmanOriginalAuxiliary::setsolarDeclination(double _solarDeclination) { this->solarDeclination = _solarDeclination; }
void SticsPenmanOriginalAuxiliary::setinsolationFraction(double _insolationFraction) { this->insolationFraction = _insolationFraction; }
void SticsPenmanOriginalAuxiliary::setnetLongwaveRadiation(double _netLongwaveRadiation) { this->netLongwaveRadiation = _netLongwaveRadiation; }
void SticsPenmanOriginalAuxiliary::setnetRadiation(double _netRadiation) { this->netRadiation = _netRadiation; }