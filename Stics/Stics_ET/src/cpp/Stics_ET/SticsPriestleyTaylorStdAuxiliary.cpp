#include "SticsPriestleyTaylorStdAuxiliary.h"
using namespace Stics_ET;

SticsPriestleyTaylorStdAuxiliary::SticsPriestleyTaylorStdAuxiliary() {}

double SticsPriestleyTaylorStdAuxiliary::getslopeVapourPressure() { return this->slopeVapourPressure; }
double SticsPriestleyTaylorStdAuxiliary::getnetRadiationEquivalentEvaporation() { return this->netRadiationEquivalentEvaporation; }
double SticsPriestleyTaylorStdAuxiliary::getpsychrometricConstant() { return this->psychrometricConstant; }
double SticsPriestleyTaylorStdAuxiliary::getequilibriumEvaporation() { return this->equilibriumEvaporation; }

void SticsPriestleyTaylorStdAuxiliary::setslopeVapourPressure(double _slopeVapourPressure) { this->slopeVapourPressure = _slopeVapourPressure; }
void SticsPriestleyTaylorStdAuxiliary::setnetRadiationEquivalentEvaporation(double _netRadiationEquivalentEvaporation) { this->netRadiationEquivalentEvaporation = _netRadiationEquivalentEvaporation; }
void SticsPriestleyTaylorStdAuxiliary::setpsychrometricConstant(double _psychrometricConstant) { this->psychrometricConstant = _psychrometricConstant; }
void SticsPriestleyTaylorStdAuxiliary::setequilibriumEvaporation(double _equilibriumEvaporation) { this->equilibriumEvaporation = _equilibriumEvaporation; }