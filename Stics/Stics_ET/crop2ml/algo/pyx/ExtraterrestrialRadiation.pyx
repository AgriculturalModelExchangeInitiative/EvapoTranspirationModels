cdef float z 
cdef float x 
cdef float y 
cdef float solar 
cdef float a 
cdef float u 
cdef float theta1 
cdef float theta2 
cdef float val 
cdef float day 
cdef float PI = 3.14159265
cdef float DEGREES_PER_HALF_TURN = 180.0
cdef float DAYS_PER_YEAR = 365.0
cdef float SPRING_REFERENCE_DAY = 80.0
cdef float ECCENTRICITY_PHASE = 0.034
cdef float OBLIQUITY_SINE = 0.3978
cdef float SOLAR_CONSTANT = 1370.0
cdef float SECONDS_PER_HOUR = 3600.0
cdef float HOURS_PER_DAY = 24.0
cdef float ECCENTRICITY_AMPLITUDE = 0.033
cdef float JOULE_TO_MEGAJOULE = 1.0e-6
cdef float NUMERICAL_TOLERANCE = 1.0e-8
day=float(dayOfYear)
theta1=2.0 * PI * (day - SPRING_REFERENCE_DAY) / DAYS_PER_YEAR
theta2=ECCENTRICITY_PHASE * (sin(2.0 * PI * day / DAYS_PER_YEAR) - sin(2.0 * PI * SPRING_REFERENCE_DAY / DAYS_PER_YEAR))
solarDeclination=asin(OBLIQUITY_SINE * sin((theta1 + theta2)))
z=solarDeclination
x=sin(z)
y=sin(latitude * (PI / DEGREES_PER_HALF_TURN))
solar=SOLAR_CONSTANT * SECONDS_PER_HOUR * HOURS_PER_DAY / PI
a=-x * y / sqrt((1.0 - (x * x)) * (1.0 - (y * y)))
extraterrestrialRadiation=0.0
if a < 1.0:
    val=0.0
    if a < 0.0:
        val=PI
        if a + 1.0 < 0.0:
            a=-1.0
        u=sqrt((1.0 - (a * a))) / a
        val=x * y * (val + atan(u) - u)
    if abs(a) < NUMERICAL_TOLERANCE:
        if abs(x) < NUMERICAL_TOLERANCE:
            val=sqrt(1.0 - (y * y))
        else:
            val=sqrt(1.0 - (x * x))
    if a > 0.0:
        u=sqrt((1.0 - (a * a))) / a
        val=x * y * (val + atan(u) - u)
    extraterrestrialRadiation=solar * (1.0 + (ECCENTRICITY_AMPLITUDE * cos(2.0 * PI / DAYS_PER_YEAR * day))) * val * JOULE_TO_MEGAJOULE
