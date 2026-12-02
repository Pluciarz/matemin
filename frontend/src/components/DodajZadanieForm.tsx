import { useState } from 'react'
import type { FormEvent } from 'react'
import type { Dzial, Zadanie } from '../types'

interface DodajZadanieFormProps {
  dzialy: Dzial[]
}

interface ZgloszoneZadaniePodglad {
  zadanie: Zadanie
  nazwaDzialu: string
}

const MIN_DLUGOSC_TRESCI = 10

function znajdzNazweDzialu(dzialy: Dzial[], dzialId: number): string {
  for (const dzial of dzialy) {
    if (dzial.id === dzialId) {
      return dzial.nazwa
    }
    if (dzial.poddzialy) {
      const poddzial = dzial.poddzialy.find((p) => p.id === dzialId)
      if (poddzial) {
        return `${dzial.nazwa} › ${poddzial.nazwa}`
      }
    }
  }
  return 'Dział nieznany'
}

export function DodajZadanieForm({ dzialy }: DodajZadanieFormProps) {
  const [tresc, setTresc] = useState('')
  const [wybranyDzialId, setWybranyDzialId] = useState('')
  const [blad, setBlad] = useState<string | null>(null)
  const [potwierdzenie, setPotwierdzenie] =
    useState<ZgloszoneZadaniePodglad | null>(null)

  const handleSubmit = (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault()

    const oczyszczonaTresc = tresc.trim()
    if (oczyszczonaTresc.length < MIN_DLUGOSC_TRESCI) {
      setBlad(
        `Treść zadania musi mieć co najmniej ${MIN_DLUGOSC_TRESCI} znaków (obecnie: ${oczyszczonaTresc.length}).`,
      )
      setPotwierdzenie(null)
      return
    }

    const dzialIdLiczba =
      wybranyDzialId !== '' ? Number(wybranyDzialId) : undefined

    const noweZadanie: Zadanie = {
      id: Date.now(),
      tresc: oczyszczonaTresc,
      status: 'OCZEKUJACE',
      dataDodania: new Date().toISOString().slice(0, 10),
      dzialId: dzialIdLiczba,
      autorId: 0,
    }

    const nazwaDzialu =
      dzialIdLiczba !== undefined
        ? znajdzNazweDzialu(dzialy, dzialIdLiczba)
        : 'Automatyczna kategoryzacja przez AI'

    setBlad(null)
    setPotwierdzenie({
      zadanie: noweZadanie,
      nazwaDzialu,
    })
    setTresc('')
    setWybranyDzialId('')
  }

  return (
    <section
      className="dodaj-zadanie-sekcja"
      aria-labelledby="dodaj-zadanie-tytul"
    >
      <div className="dodaj-zadanie-karta">
        <header className="dodaj-zadanie-naglowek">
          <h2 id="dodaj-zadanie-tytul">Dodaj nowe zadanie</h2>
          <p className="dodaj-zadanie-opis">
            Prześlij treść zadania maturalnego do bazy MateMin.
          </p>
        </header>

        <div className="moderacja-info" role="note">
          <strong>Informacja o moderacji:</strong> Zgłoszone zadanie otrzyma
          status <code>OCZEKUJACE</code> i pojawi się w bazie po zatwierdzeniu
          przez moderatora.
        </div>

        <form className="dodaj-zadanie-form" onSubmit={handleSubmit} noValidate>
          <div className="form-grupa">
            <label htmlFor="zadanie-tresc" className="form-label">
              Treść zadania <span className="form-wymagane">*</span>
            </label>
            <textarea
              id="zadanie-tresc"
              className={`form-textarea ${blad ? 'form-pole-blad' : ''}`}
              rows={5}
              placeholder="Wpisz treść zadania (minimum 10 znaków)..."
              value={tresc}
              onChange={(e) => {
                setTresc(e.target.value)
                if (blad) setBlad(null)
              }}
              aria-invalid={blad !== null}
              aria-describedby={
                blad ? 'zadanie-tresc-blad' : 'zadanie-tresc-pomoc'
              }
            />
            <span id="zadanie-tresc-pomoc" className="form-pomoc">
              Minimum {MIN_DLUGOSC_TRESCI} znaków po usunięciu zbędnych spacji
              (obecnie: {tresc.trim().length}).
            </span>
            {blad && (
              <p
                id="zadanie-tresc-blad"
                className="form-blad-komunikat"
                role="alert"
                aria-live="polite"
              >
                {blad}
              </p>
            )}
          </div>

          <div className="form-grupa">
            <label htmlFor="zadanie-dzial" className="form-label">
              Dział lub poddział
            </label>
            <select
              id="zadanie-dzial"
              className="form-select"
              value={wybranyDzialId}
              onChange={(e) => setWybranyDzialId(e.target.value)}
            >
              <option value="">
                Automatyczna kategoryzacja przez AI (opcjonalnie)
              </option>
              {dzialy.map((dzial) =>
                dzial.poddzialy && dzial.poddzialy.length > 0 ? (
                  <optgroup key={dzial.id} label={dzial.nazwa}>
                    <option value={dzial.id}>
                      {dzial.nazwa} (cały dział)
                    </option>
                    {dzial.poddzialy.map((poddzial) => (
                      <option key={poddzial.id} value={poddzial.id}>
                        {poddzial.nazwa}
                      </option>
                    ))}
                  </optgroup>
                ) : (
                  <option key={dzial.id} value={dzial.id}>
                    {dzial.nazwa}
                  </option>
                ),
              )}
            </select>
          </div>

          <div className="form-akcje">
            <button type="submit" className="btn-wyslij-zadanie">
              Wyślij zadanie
            </button>
          </div>
        </form>

        <div aria-live="polite">
          {potwierdzenie && (
            <div className="sukces-komunikat" role="status">
              <div className="sukces-naglowek">
                <strong>Zadanie zostało wysłane do moderacji</strong>
                <span className="status-tag status-oczekujace">
                  {potwierdzenie.zadanie.status}
                </span>
              </div>
              <p className="sukces-szczegoly">
                <strong>Dział:</strong> {potwierdzenie.nazwaDzialu} ·{' '}
                <strong>Data:</strong> {potwierdzenie.zadanie.dataDodania}
              </p>
              <blockquote className="sukces-podglad-tresci">
                {potwierdzenie.zadanie.tresc}
              </blockquote>
            </div>
          )}
        </div>
      </div>
    </section>
  )
}
