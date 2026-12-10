import numpy
from math import *

def model_insolationfraction(float globalRadiation,
                             float extraterrestrialRadiation,
                             float angstromA,
                             float angstromB):
    """
    Relative insolation fraction
    Author: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    Reference: Penman H.L. (1948) Proc. R. Soc. London A 193, 120-145; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: utilities/climate/calpenman.f90 l. 60-62 (fracinsol, with the clamps to 0 and 1)
    Institution: INRAE
    ExtendedDescription: Relative insolation fraction, dimensionless, the share of the day during which the sun was not obscured, inverted from the measured global radiation: fracinsol = (Rg / Rg_extra - 0.18) / 0.62, then clipped to [0, 1] (utilities/climate/calpenman.f90 l. 60-62). The two literals are the Angstrom-Prescott coefficients, a = 0.18 and a + b = 0.80, and STICS hard-codes them; they are exposed here as the inputs angstromA and angstromB, defaulting to those values, because they are site-dependent calibration constants and the AgMIP ET2 comparison may need them changed. The clipping is not cosmetic: it is active on very overcast days, where the raw ratio falls below 0.18, and on days when the measured radiation exceeds the clear-sky estimate, which happens near the equinoxes and under broken cloud. This quantity feeds only the net longwave term, so the clipping bounds rather than distorts the resulting ET.
    ShortDescription: Relative insolation fraction from the Angstrom-Prescott relationship, clipped to [0, 1], as STICS computes it in calpenman.f90.
    """

    cdef float insolationFraction
    insolationFraction=(globalRadiation / extraterrestrialRadiation - angstromA) / angstromB
    insolationFraction=max(insolationFraction, 0.0)
    insolationFraction=min(insolationFraction, 1.0)
    return  insolationFraction



