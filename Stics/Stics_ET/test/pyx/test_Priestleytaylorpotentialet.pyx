#'Test generation'

from priestleytaylorpotentialet import *
from math import *
import numpy
 
 

def test_test1():
    params = priestleytaylorpotentialet(
    alphaPT = 1.26,
    equilibriumEvaporation = 1.2082,
     )
    potentialEvapotranspiration_estimated = round(params, 4)
    potentialEvapotranspiration_computed = 1.5223
    assert (potentialEvapotranspiration_estimated == potentialEvapotranspiration_computed)