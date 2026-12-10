#include "SticsPenmanStdComponent.h"
using namespace Stics_ET;
SticsPenmanStdComponent::SticsPenmanStdComponent()
{
       
}


double SticsPenmanStdComponent::getlatentHeat(){ return this->latentHeat; }

void SticsPenmanStdComponent::setlatentHeat(double _latentHeat)
{
    _PsychrometricConstantFromLatentHeat.setlatentHeat(_latentHeat);
    _PenmanPotentialET.setlatentHeat(_latentHeat);
}
void SticsPenmanStdComponent::Calculate_Model(SticsPenmanStdState &s, SticsPenmanStdState &s1, SticsPenmanStdRate &r, SticsPenmanStdAuxiliary &a, SticsPenmanStdExogenous &ex)
{
    _PsychrometricConstantFromLatentHeat.Calculate_Model(s, s1, r, a, ex);
    _PenmanPotentialET.Calculate_Model(s, s1, r, a, ex);
}
SticsPenmanStdComponent::SticsPenmanStdComponent(SticsPenmanStdComponent& toCopy)
{
    latentHeat = toCopy.getlatentHeat();
}