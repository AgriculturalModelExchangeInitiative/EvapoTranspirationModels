#include "SticsPenmanStdAuxiliary.h"
using namespace Stics_ET;

SticsPenmanStdAuxiliary::SticsPenmanStdAuxiliary() {}

double SticsPenmanStdAuxiliary::getnetRadiation() { return this->netRadiation; }
double SticsPenmanStdAuxiliary::getslopeVapourPressure() { return this->slopeVapourPressure; }
double SticsPenmanStdAuxiliary::getsaturationDeficit() { return this->saturationDeficit; }
double SticsPenmanStdAuxiliary::getpsychrometricConstant() { return this->psychrometricConstant; }

void SticsPenmanStdAuxiliary::setnetRadiation(double _netRadiation) { this->netRadiation = _netRadiation; }
void SticsPenmanStdAuxiliary::setslopeVapourPressure(double _slopeVapourPressure) { this->slopeVapourPressure = _slopeVapourPressure; }
void SticsPenmanStdAuxiliary::setsaturationDeficit(double _saturationDeficit) { this->saturationDeficit = _saturationDeficit; }
void SticsPenmanStdAuxiliary::setpsychrometricConstant(double _psychrometricConstant) { this->psychrometricConstant = _psychrometricConstant; }