namespace ClinicApp.Managers;

using System;
using System.Collections.Generic;
using System.Linq;
using ClinicApp.Models;

public class AppointmentFilter
{
    private Func<Appointment, bool>? _predicate;

    public AppointmentFilter Add(Func<Appointment, bool> predicate)
    {
        if (_predicate == null)
        {
            _predicate = predicate;
        }
        else
        {
            var current = _predicate;
            _predicate = a => current(a) && predicate(a);
        }
        return this;
    }

    public AppointmentFilter And(Func<Appointment, bool> predicate)
    {
        return Add(predicate);
    }

    public AppointmentFilter Or(Func<Appointment, bool> predicate)
    {
        if (_predicate == null)
        {
            _predicate = predicate;
        }
        else
        {
            var current = _predicate;
            _predicate = a => current(a) || predicate(a);
        }
        return this;
    }

    public AppointmentFilter Negate()
    {
        if (_predicate != null)
        {
            var current = _predicate;
            _predicate = a => !current(a);
        }
        else
        {
            _predicate = a => false;
        }
        return this;
    }

    public IEnumerable<Appointment> Apply(IEnumerable<Appointment> source)
    {
        if (_predicate == null)
        {
            return source;
        }
        return source.Where(_predicate);
    }

    public void Reset()
    {
        _predicate = null;
    }
}