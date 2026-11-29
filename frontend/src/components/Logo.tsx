type LogoProps = {
  className?: string
}

export default function Logo({ className = 'size-8' }: LogoProps) {
  return <img src="/favicon.svg" alt="" className={className} />
}
