#include "PsychrometricConstant.h"
#include "LatentHeatOfVaporization.h"
#include "SlopeSaturationVapourPressure.h"
#include "SaturationVapourPressureDeficit.h"
#include "ExtraterrestrialRadiation.h"
#include "InsolationFraction.h"
#include "NetRadiation.h"
#include "PenmanPotentialET.h"

namespace Stics_ET {
class SticsPenmanOriginalComponent
{
    private:
        double atmosphericPressure ;
        bool prescribeLatentHeat ;
        double latentHeatPrescribed ;
        double latitude ;
        double angstromA ;
        double angstromB ;
        double albedo ;
    public:
        SticsPenmanOriginalComponent();
        SticsPenmanOriginalComponent(SticsPenmanOriginalComponent& copy);
        void Calculate_Model(SticsPenmanOriginalState &s, SticsPenmanOriginalState &s1, SticsPenmanOriginalRate &r, SticsPenmanOriginalAuxiliary &a, SticsPenmanOriginalExogenous &ex);
        void Init(SticsPenmanOriginalState &s, SticsPenmanOriginalState &s1, SticsPenmanOriginalRate &r, SticsPenmanOriginalAuxiliary &a, SticsPenmanOriginalExogenous &ex);
        double getatmosphericPressure();
        void setatmosphericPressure(double _atmosphericPressure);
        bool getprescribeLatentHeat();
        void setprescribeLatentHeat(bool _prescribeLatentHeat);
        double getlatentHeatPrescribed();
        void setlatentHeatPrescribed(double _latentHeatPrescribed);
        double getlatitude();
        void setlatitude(double _latitude);
        double getangstromA();
        void setangstromA(double _angstromA);
        double getangstromB();
        void setangstromB(double _angstromB);
        double getalbedo();
        void setalbedo(double _albedo);

        PsychrometricConstant _PsychrometricConstant;
        LatentHeatOfVaporization _LatentHeatOfVaporization;
        SlopeSaturationVapourPressure _SlopeSaturationVapourPressure;
        SaturationVapourPressureDeficit _SaturationVapourPressureDeficit;
        ExtraterrestrialRadiation _ExtraterrestrialRadiation;
        InsolationFraction _InsolationFraction;
        NetRadiation _NetRadiation;
        PenmanPotentialET _PenmanPotentialET;

};
}
