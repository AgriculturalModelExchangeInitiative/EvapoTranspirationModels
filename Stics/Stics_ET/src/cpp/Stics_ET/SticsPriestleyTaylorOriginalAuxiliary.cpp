#include "SticsPriestleyTaylorOriginalAuxiliary.h"
using namespace Stics_ET;

SticsPriestleyTaylorOriginalAuxiliary::SticsPriestleyTaylorOriginalAuxiliary() {}

double SticsPriestleyTaylorOriginalAuxiliary::getpsychrometricConstant() { return this->psychrometricConstant; }
double SticsPriestleyTaylorOriginalAuxiliary::getslopeVapourPressure() { return this->slopeVapourPressure; }
double SticsPriestleyTaylorOriginalAuxiliary::getnetRadiationEquivalentEvaporation() { return this->netRadiationEquivalentEvaporation; }
double SticsPriestleyTaylorOriginalAuxiliary::getequilibriumEvaporation() { return this->equilibriumEvaporation; }

void SticsPriestleyTaylorOriginalAuxiliary::setpsychrometricConstant(double _psychrometricConstant) { this->psychrometricConstant = _psychrometricConstant; }
void SticsPriestleyTaylorOriginalAuxiliary::setslopeVapourPressure(double _slopeVapourPressure) { this->slopeVapourPressure = _slopeVapourPressure; }
void SticsPriestleyTaylorOriginalAuxiliary::setnetRadiationEquivalentEvaporation(double _netRadiationEquivalentEvaporation) { this->netRadiationEquivalentEvaporation = _netRadiationEquivalentEvaporation; }
void SticsPriestleyTaylorOriginalAuxiliary::setequilibriumEvaporation(double _equilibriumEvaporation) { this->equilibriumEvaporation = _equilibriumEvaporation; }