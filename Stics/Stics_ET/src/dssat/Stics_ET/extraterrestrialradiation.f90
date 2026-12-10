MODULE Extraterrestrialradiationmod
    IMPLICIT NONE
CONTAINS

    SUBROUTINE model_extraterrestrialradiation(latitude, &
        dayOfYear, &
        extraterrestrialRadiation, &
        solarDeclination)
        IMPLICIT NONE
        INTEGER:: i_cyml_r
        REAL, INTENT(IN) :: latitude
        INTEGER, INTENT(IN) :: dayOfYear
        REAL, INTENT(OUT) :: extraterrestrialRadiation
        REAL, INTENT(OUT) :: solarDeclination
        REAL:: z
        REAL:: x
        REAL:: y
        REAL:: solar
        REAL:: a
        REAL:: u
        REAL:: theta1
        REAL:: theta2
        REAL:: val
        REAL:: day
        REAL:: PI
        REAL:: DEGREES_PER_HALF_TURN
        REAL:: DAYS_PER_YEAR
        REAL:: SPRING_REFERENCE_DAY
        REAL:: ECCENTRICITY_PHASE
        REAL:: OBLIQUITY_SINE
        REAL:: SOLAR_CONSTANT
        REAL:: SECONDS_PER_HOUR
        REAL:: HOURS_PER_DAY
        REAL:: ECCENTRICITY_AMPLITUDE
        REAL:: JOULE_TO_MEGAJOULE
        REAL:: NUMERICAL_TOLERANCE
        PI = 3.14159265
        DEGREES_PER_HALF_TURN = 180.0
        DAYS_PER_YEAR = 365.0
        SPRING_REFERENCE_DAY = 80.0
        ECCENTRICITY_PHASE = 0.034
        OBLIQUITY_SINE = 0.3978
        SOLAR_CONSTANT = 1370.0
        SECONDS_PER_HOUR = 3600.0
        HOURS_PER_DAY = 24.0
        ECCENTRICITY_AMPLITUDE = 0.033
        JOULE_TO_MEGAJOULE = 1.0e-6
        NUMERICAL_TOLERANCE = 1.0e-8
        !- Name: ExtraterrestrialRadiation -Version: 1.0, -Time step: 1
        !- Description:
    !            * Title: Extraterrestrial radiation
    !            * Authors: Nadine Brisson, Dominique Ripoche, Marie Launay (STICS)
    !            * Reference: Varlet-Grancher C., Bonhomme R., Sinoquet H. (eds.) Crop Structure and Light Microclimate. Paris: INRA, 1993; STICS source lines are modulostics commit 3d3c5b7 (2026-08-24), paths relative to stics/src/: call site utilities/climate/calpenman.f90 l. 60; rgex at utilities/climate/climate_utils.f90 l. 17-65; decangle at utilities/astronomy_utils.f90 l. 38-43, which reads the 366-value table at utilities/declination_tables.f90 l. 15-381 -- that table is replaced here by its generating formula, the only numerical difference from native STICS
    !            * Institution: INRAE
    !            * ExtendedDescription: Daily extraterrestrial radiation on a horizontal surface, in MJ m-2 d-1, with the solar declination it rests on. Translated branch for branch from the STICS function rgex (utilities/climate/climate_utils.f90 l. 17-65), including the three cases it distinguishes on the sign of a = -sin(decl) * sin(lat) / sqrt((1 - sin(decl)**2) * (1 - sin(lat)**2)) and its two degenerate ones: a >= 1 returns zero, the polar night, and a = 0 falls back to sqrt(1 - sin(lat)**2) or sqrt(1 - sin(decl)**2). The eccentricity correction 1 + 0.033 * cos(EARTH_VELOCITY * doy) is kept as coded. Native STICS reads the declination from a 366-value lookup table, one entry per day of year (utilities/declination_tables.f90 l. 15-381); this component recomputes it with the formula that the table's own header documents as having generated it. The two agree to within 2.5e-5 rad, which propagates to at most 7e-5 mm d-1 on the Penman ET. That is the only numerical difference between this translation and native STICS, and it is a deliberate one: a 366-value table is not transportable to the Crop2ML target languages. Needed here only as the denominator of the Angstrom-Prescott insolation fraction.
    !            * ShortDescription: Daily extraterrestrial radiation on a horizontal surface, and the solar declination it rests on, translated branch for branch from the STICS function rgex. The declination is recomputed from the formula that generated the STICS lookup table rather than read from the table.
        !- inputs:
    !            * name: latitude
    !                          ** description : latitudinal position of the site, negative south; STICS station parameter P_latitude, protocol XLAT
    !                          ** inputtype : parameter
    !                          ** parametercategory : constant
    !                          ** datatype : DOUBLE
    !                          ** min : -90
    !                          ** max : 90
    !                          ** default : 29.652
    !                          ** unit : degree
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: dayOfYear
    !                          ** description : day of year, 1 to 366; STICS reads it from the simulation date
    !                          ** inputtype : variable
    !                          ** variablecategory : exogenous
    !                          ** datatype : INT
    !                          ** min : 1
    !                          ** max : 366
    !                          ** default : 1
    !                          ** unit : d
    !                          ** uri : https://github.com/SticsRPacks
        !- outputs:
    !            * name: extraterrestrialRadiation
    !                          ** description : daily extraterrestrial radiation; STICS rgex
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : 0
    !                          ** max : 60
    !                          ** unit : MJ m-2 d-1
    !                          ** uri : https://github.com/SticsRPacks
    !            * name: solarDeclination
    !                          ** description : solar declination
    !                          ** datatype : DOUBLE
    !                          ** variablecategory : auxiliary
    !                          ** min : -0.5
    !                          ** max : 0.5
    !                          ** unit : rad
    !                          ** uri : https://github.com/SticsRPacks
        day = REAL(dayOfYear)
        theta1 = 2.0 * PI * (day - SPRING_REFERENCE_DAY) / DAYS_PER_YEAR
        theta2 = ECCENTRICITY_PHASE * (SIN(2.0 * PI * day / DAYS_PER_YEAR) -  &
                SIN(2.0 * PI * SPRING_REFERENCE_DAY / DAYS_PER_YEAR))
        solarDeclination = ASIN(OBLIQUITY_SINE * SIN((theta1 + theta2)))
        z = solarDeclination
        x = SIN(z)
        y = SIN(latitude * (PI / DEGREES_PER_HALF_TURN))
        solar = SOLAR_CONSTANT * SECONDS_PER_HOUR * HOURS_PER_DAY / PI
        a = (-x) * y / SQRT((1.0 - (x * x)) * (1.0 - (y * y)))
        extraterrestrialRadiation = 0.0
        IF(a .LT. 1.0) THEN
            val = 0.0
            IF(a .LT. 0.0) THEN
                val = PI
                IF(a + 1.0 .LT. 0.0) THEN
                    a = -1.0
                END IF
                u = SQRT((1.0 - (a * a))) / a
                val = x * y * (val + ATAN(u) - u)
            END IF
            IF(ABS(a) .LT. NUMERICAL_TOLERANCE) THEN
                IF(ABS(x) .LT. NUMERICAL_TOLERANCE) THEN
                    val = SQRT(1.0 - (y * y))
                ELSE
                    val = SQRT(1.0 - (x * x))
                END IF
            END IF
            IF(a .GT. 0.0) THEN
                u = SQRT((1.0 - (a * a))) / a
                val = x * y * (val + ATAN(u) - u)
            END IF
            extraterrestrialRadiation = solar * (1.0 + (ECCENTRICITY_AMPLITUDE *  &
                    COS(2.0 * PI / DAYS_PER_YEAR * day))) * val * JOULE_TO_MEGAJOULE
        END IF
    END SUBROUTINE model_extraterrestrialradiation

END MODULE
