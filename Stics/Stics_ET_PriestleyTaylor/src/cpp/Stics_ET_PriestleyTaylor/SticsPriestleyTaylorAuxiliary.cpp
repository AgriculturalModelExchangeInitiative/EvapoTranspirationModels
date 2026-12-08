#include "SticsPriestleyTaylorAuxiliary.h"
using namespace Stics_ET_PriestleyTaylor;

SticsPriestleyTaylorAuxiliary::SticsPriestleyTaylorAuxiliary() {}

double SticsPriestleyTaylorAuxiliary::getpsychrometricConstant() { return this->psychrometricConstant; }
double SticsPriestleyTaylorAuxiliary::getslopeVapourPressure() { return this->slopeVapourPressure; }
double SticsPriestleyTaylorAuxiliary::getnetRadiationEquivalentEvaporation() { return this->netRadiationEquivalentEvaporation; }
double SticsPriestleyTaylorAuxiliary::getequilibriumEvaporation() { return this->equilibriumEvaporation; }

void SticsPriestleyTaylorAuxiliary::setpsychrometricConstant(double _psychrometricConstant) { this->psychrometricConstant = _psychrometricConstant; }
void SticsPriestleyTaylorAuxiliary::setslopeVapourPressure(double _slopeVapourPressure) { this->slopeVapourPressure = _slopeVapourPressure; }
void SticsPriestleyTaylorAuxiliary::setnetRadiationEquivalentEvaporation(double _netRadiationEquivalentEvaporation) { this->netRadiationEquivalentEvaporation = _netRadiationEquivalentEvaporation; }
void SticsPriestleyTaylorAuxiliary::setequilibriumEvaporation(double _equilibriumEvaporation) { this->equilibriumEvaporation = _equilibriumEvaporation; }