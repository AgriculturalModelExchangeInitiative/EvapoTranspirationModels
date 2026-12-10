#%%CyML Model End%%

def tvar(float temperature):
    cdef float res_cyml 
    cdef float PI = 3.14159265
    cdef float DEGREES_PER_HALF_TURN = 180.0
    cdef float TVAR_SCALE = 6.1070
    cdef float TVAR_EXPONENT = 8.827
    cdef float TVAR_TEMPERATURE_DIVISOR = 3.0
    res_cyml=TVAR_SCALE * pow((1.0 + (sqrt(2.0) * sin(temperature / TVAR_TEMPERATURE_DIVISOR * (PI / DEGREES_PER_HALF_TURN)))), TVAR_EXPONENT)
    return res_cyml
